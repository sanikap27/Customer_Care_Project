using CustomerCareProject.Data;
using Microsoft.EntityFrameworkCore;
using CustomerCareProject.DTO;
using CustomerCareProject;
using CustomerCareProject.Models;
using CustomerCareProject.Services;



namespace CustomerCareProject.Services.Notifications
{
	public class NotificationService : INotificationService
	{
		private readonly CustomerCareContext _context;
		public NotificationService(CustomerCareContext context)
		{
			_context = context;
		}



		public async Task<IEnumerable<NotificationDto>> GetNotifications()

		{

			return await _context.Notifications

				.Select(n => new NotificationDto

				{

					NotificationId = n.NotificationId,

					UserId = n.UserId,

					Message = n.Message,

					Category = n.Category,

					Status = n.Status,

					CreatedDate = n.CreatedDate

				})

				.ToListAsync();

		}


		public async Task<IEnumerable<NotificationDto>> GetUserNotifications(int userId)

		{

			return await _context.Notifications

				.Where(n => n.UserId == userId)

				.Select(n => new NotificationDto

				{

					NotificationId = n.NotificationId,

					UserId = n.UserId,

					Message = n.Message,

					Category = n.Category,

					Status = n.Status,

					CreatedDate = n.CreatedDate

				})

				.ToListAsync();

		}



		public async Task<NotificationDto> GetNotificationById(int id)
		{
			var notification = await _context.Notifications.FindAsync(id);
			if (notification == null)
				return null;
			return new NotificationDto
			{
				NotificationId = notification.NotificationId,
				UserId = notification.UserId,
				Message = notification.Message,
				Category = notification.Category,
				Status = notification.Status,
				CreatedDate = notification.CreatedDate
			};
		}
		public async Task<NotificationDto> CreateNotification(NotificationDto dto)
		{
			var notification = new NotificationModel
			{
				UserId = dto.UserId,
				Message = dto.Message,
				Category = dto.Category,
				Status = dto.Status,
				CreatedDate = dto.CreatedDate
			};
			_context.Notifications.Add(notification);
			await _context.SaveChangesAsync();
			dto.NotificationId = notification.NotificationId;
			return dto;
		}
		public async Task<bool> DeleteNotification(int id)
		{
			var notification = await _context.Notifications.FindAsync(id);
			if (notification == null)
				return false;
			_context.Notifications.Remove(notification);
			await _context.SaveChangesAsync();
			return true;
		}

		// UPDATE STATUS

		public async Task<bool> UpdateNotificationStatus(int id, string status)

		{

			var notification = await _context.Notifications.FindAsync(id);

			if (notification == null)

				return false;

			notification.Status = status;

			await _context.SaveChangesAsync();

			return true;
		}// UPDATE STATUS


		

		}
	}
