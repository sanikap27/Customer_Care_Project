using CustomerCareProject.Services.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerCareProject.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class NotificationController : ControllerBase
	{
		private readonly INotificationService _service;
		public NotificationController(INotificationService service)
		{
			_service = service;
		}
		// GET: api/Notification
		[HttpGet]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> GetNotifications()
		{
			var notifications = await _service.GetNotifications();
			return Ok(notifications);
		}
		// GET: api/Notification/user/5
		[HttpGet("user/{userId}")]
		[Authorize]
		public async Task<IActionResult> GetUserNotifications(int userId)
		{
			var notifications = await _service.GetUserNotifications(userId);
			return Ok(notifications);
		}
		// POST: api/Notification
		[HttpPost]
		[Authorize(Roles = "Admin,Billing,Agent")]
		public async Task<IActionResult> CreateNotification(NotificationDto dto)
		{
			var result = await _service.CreateNotification(dto);
			return Ok(new
			{
				message = "Notification created successfully",
				data = result
			});
		}
		// PUT: api/Notification/status/5
		[HttpPut("status/{id}")]
		[Authorize(Roles = "Customer")]
		public async Task<IActionResult> UpdateNotificationStatus(int id, string status)
		{
			var result = await _service.UpdateNotificationStatus(id, status);
			if (!result)
				return NotFound(new { message = "Notification not found" });
			return Ok(new { message = "Notification status updated successfully" });
		}
		// DELETE: api/Notification/5
		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> DeleteNotification(int id)
		{
			var result = await _service.DeleteNotification(id);
			if (!result)
				return NotFound(new { message = "Notification not found" });
			return Ok(new { message = "Notification deleted successfully" });
		}
	}
}
