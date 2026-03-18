using CustomerCareProject.Data;
using CustomerCareProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerCareProject.Services.ServiceOrdersRequests
{
	public class ServiceOrderService : IServiceOrderService
	{
		private readonly CustomerCareContext _context;
		public ServiceOrderService(CustomerCareContext context)
		{
			_context = context;
		}
		public async Task<IEnumerable<ServiceOrderDto>> GetOrders()
		{
			return await _context.ServiceOrders
				.Select(o => new ServiceOrderDto
				{
					ServiceOrderId = o.ServiceOrderId,
					ServiceAccountId = o.ServiceAccountId,
					PremiseId = o.PremiseId,
					OrderType = o.OrderType,
					ScheduledDate = o.ScheduledDate,
					CompletionDate = o.CompletionDate,
					Status = o.Status
				})
				.ToListAsync();
		}
		public async Task<ServiceOrderDto> GetOrderById(int id)
		{
			var order = await _context.ServiceOrders.FindAsync(id);
			if (order == null)
				return null;
			return new ServiceOrderDto
			{
				ServiceOrderId = order.ServiceOrderId,
				ServiceAccountId = order.ServiceAccountId,
				PremiseId = order.PremiseId,
				OrderType = order.OrderType,
				ScheduledDate = order.ScheduledDate,
				CompletionDate = order.CompletionDate,
				Status = order.Status
			};
		}
		public async Task<ServiceOrderDto> CreateOrder(ServiceOrderDto dto)
		{
			var order = new ServiceOrderModel
			{
				ServiceAccountId = dto.ServiceAccountId,
				PremiseId = dto.PremiseId,
				OrderType = dto.OrderType,
				ScheduledDate = dto.ScheduledDate,
				CompletionDate = dto.CompletionDate,
				Status = dto.Status
			};
			_context.ServiceOrders.Add(order);
			await _context.SaveChangesAsync();
			dto.ServiceOrderId = order.ServiceOrderId;
			return dto;
		}
		public async Task<bool> DeleteOrder(int id)
		{
			var order = await _context.ServiceOrders.FindAsync(id);
			if (order == null)
				return false;
			_context.ServiceOrders.Remove(order);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<ServiceOrderDto> UpdateOrder(int id, ServiceOrderDto dto)

		{

			var order = await _context.ServiceOrders.FindAsync(id);

			if (order == null)

				return null;

			order.ServiceAccountId = dto.ServiceAccountId;

			order.PremiseId = dto.PremiseId;

			order.OrderType = dto.OrderType;

			order.ScheduledDate = dto.ScheduledDate;

			order.CompletionDate = dto.CompletionDate;

			order.Status = dto.Status;

			await _context.SaveChangesAsync();

			return dto;

		}

	}
}
