using CustomerCareProject.Data;
using CustomerCareProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerCareProject.Services.ServiceOrdersRequests
{
	public class ServiceRequestService : IServiceRequestService
	{
		private readonly CustomerCareContext _context;
		public ServiceRequestService(CustomerCareContext context)
		{
			_context = context;
		}
		public async Task<IEnumerable<ServiceRequestDto>> GetRequests()
		{
			return await _context.ServiceRequests
				.Select(r => new ServiceRequestDto
				{
					ServiceRequestId = r.ServiceRequestId,
					CustomerId = r.CustomerId,
					RequestType = r.RequestType,
					CreatedDate = r.CreatedDate,
					Priority = r.Priority,
					Status = r.Status
				}).ToListAsync();
		}
		public async Task<ServiceRequestDto> GetRequestById(int id)
		{
			var request = await _context.ServiceRequests.FindAsync(id);
			if (request == null)
				return null;
			return new ServiceRequestDto
			{
				ServiceRequestId = request.ServiceRequestId,
				CustomerId = request.CustomerId,
				RequestType = request.RequestType,
				CreatedDate = request.CreatedDate,
				Priority = request.Priority,
				Status = request.Status
			};
		}
		public async Task<ServiceRequestDto> CreateRequest(ServiceRequestDto dto)
		{
			var request = new ServiceRequestModel
			{
				CustomerId = dto.CustomerId,
				RequestType = dto.RequestType,
				CreatedDate = dto.CreatedDate,
				Priority = dto.Priority,
				Status = dto.Status
			};
			_context.ServiceRequests.Add(request);
			await _context.SaveChangesAsync();
			dto.ServiceRequestId = request.ServiceRequestId;
			return dto;
		}
		public async Task<ServiceRequestDto> UpdateRequest(int id, ServiceRequestDto dto)
		{
			var request = await _context.ServiceRequests.FindAsync(id);
			if (request == null)
				return null;
			request.RequestType = dto.RequestType;
			request.Priority = dto.Priority;
			request.Status = dto.Status;
			await _context.SaveChangesAsync();
			return dto;
		}
		public async Task<bool> DeleteRequest(int id)
		{
			var request = await _context.ServiceRequests.FindAsync(id);
			if (request == null)
				return false;
			_context.ServiceRequests.Remove(request);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
