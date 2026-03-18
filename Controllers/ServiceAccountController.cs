using CustomerCareProject.Services.CustomerAccountPremise;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerCareProject.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ServiceAccountController : ControllerBase
	{
		private readonly IServiceAccountService _service;
		public ServiceAccountController(IServiceAccountService service)
		{
			_service = service;
		}
		// GET: api/ServiceAccount
		[HttpGet]
		[Authorize(Roles ="Admin,Agent")]
		public async Task<IEnumerable<ServiceAccountDto>> GetServiceAccounts()
		{
			return await _service.GetServiceAccounts();
		}
		// GET: api/ServiceAccount/5
		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Agent")]
		public async Task<ServiceAccountDto> GetServiceAccountById(int id)
		{
			return await _service.GetServiceAccountById(id);
		}
		// POST: api/ServiceAccount
		[HttpPost]
		[Authorize(Roles = "Admin")]
		public async Task<ServiceAccountDto> CreateServiceAccount(ServiceAccountDto dto)
		{
			return await _service.CreateServiceAccount(dto);
		}
		// DELETE: api/ServiceAccount/5
		[HttpDelete("{id}")]

		[Authorize(Roles = "Admin")]

		public async Task<IActionResult> DeleteServiceAccount(int id)

		{

			var result = await _service.DeleteServiceAccount(id);

			if (!result)

				return NotFound(new { message = "Service Account not found" });

			return Ok(new { message = "Service Account deleted successfully" });

		}







		// UPDATE
		[HttpPut("{id}")]

		[Authorize(Roles = "Admin")]

		public async Task<IActionResult> UpdateServiceAccount(int id, ServiceAccountDto dto)

		{

			var result = await _service.UpdateServiceAccount(id, dto);

			if (result == null)

				return NotFound(new { message = "Service Account not found" });

			return Ok(new { message = "Service Account updated successfully" });

		}




	}
}
