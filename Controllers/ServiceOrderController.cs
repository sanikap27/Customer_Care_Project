using CustomerCareProject.Services.ServiceOrdersRequests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace CustomerCareProject.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ServiceOrderController : ControllerBase
	{
		private readonly IServiceOrderService _service;
		public ServiceOrderController(IServiceOrderService service)
		{
			_service = service;
		}
		// GET: api/ServiceOrder
		[HttpGet]
		[Authorize(Roles ="Admin,Agent")]
		public async Task<IEnumerable<ServiceOrderDto>> GetOrders()
		{
			return await _service.GetOrders();
		}
		// GET: api/ServiceOrder/5
		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Agent")]
		public async Task<ServiceOrderDto> GetOrderById(int id)
		{
			return await _service.GetOrderById(id);
		}
		// POST: api/ServiceOrder
		[HttpPost]
		public async Task<ServiceOrderDto> CreateOrder(ServiceOrderDto dto)
		{
			return await _service.CreateOrder(dto);
		}
		// PUT: api/ServiceOrder/5
		[HttpPut("{id}")]

		[Authorize(Roles = "Admin,Agent")]

		public async Task<IActionResult> UpdateOrder(int id, ServiceOrderDto dto)

		{

			var result = await _service.UpdateOrder(id, dto);

			if (result == null)

				return NotFound(new { message = "Service Order not found" });

			return Ok(new { message = "Service Order updated successfully" });

		}

		// DELETE: api/ServiceOrder/5
		[HttpDelete("{id}")]

		[Authorize(Roles = "Admin")]

		public async Task<IActionResult> DeleteOrder(int id)

		{

			var result = await _service.DeleteOrder(id);

			if (!result)

				return NotFound(new { message = "Service Order not found" });

			return Ok(new { message = "Service Order deleted successfully" });

		}

	}
}
