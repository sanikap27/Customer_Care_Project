using CustomerCareProject.Services.ServiceOrdersRequests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CustomerCareProject.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ServiceRequestController : ControllerBase
	{
		private readonly IServiceRequestService _service;
		public ServiceRequestController(IServiceRequestService service)
		{
			_service = service;
		}



		// GET: api/ServiceRequest
		[HttpGet]
		[Authorize(Roles="Admin,Agent")]
		public async Task<IEnumerable<ServiceRequestDto>> GetRequests()
		{
			return await _service.GetRequests();
		}



		// GET: api/ServiceRequest/5
		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Agent")]
		public async Task<ServiceRequestDto> GetRequestById(int id)
		{
			return await _service.GetRequestById(id);
		}


		// POST: api/ServiceRequest
		[HttpPost]
		[Authorize(Roles ="Customer")]
		public async Task<ServiceRequestDto> CreateRequest(ServiceRequestDto dto)
		{
			return await _service.CreateRequest(dto);
		}



		// PUT: api/ServiceRequest/5
		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Agent")]
		public async Task<ServiceRequestDto> UpdateRequest(int id, ServiceRequestDto dto)
		{
			return await _service.UpdateRequest(id, dto);
		}
		// DELETE: api/ServiceRequest/5
		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<bool> DeleteRequest(int id)
		{
			return await _service.DeleteRequest(id);
		}
	}
}
