using CustomerCareProject.Services.Billing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerCareProject.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BillingCycleController : ControllerBase
	{
		private readonly IBillingCycleService _service;
		public BillingCycleController(IBillingCycleService service)
		{
			_service = service;
		}
		// GET: api/BillingCycle
		[HttpGet]
		[Authorize(Roles ="Admin,Billing")]
		public async Task<IEnumerable<BillingCycleDto>> GetBillingCycles()
		{
			return await _service.GetBillingCycles();
		}
		// GET: api/BillingCycle/5
		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Billing")]
		public async Task<BillingCycleDto> GetBillingCycleById(int id)
		{
			return await _service.GetBillingCycleById(id);
		}
		// POST: api/BillingCycle
		[HttpPost]
		[Authorize(Roles = "Billing")]
		public async Task<BillingCycleDto> CreateBillingCycle(BillingCycleDto dto)
		{
			return await _service.CreateBillingCycle(dto);
		}





		// UPDATE billing cycle
		[Authorize(Roles = "Billing")]
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateBillingCycle(int id, BillingCycleDto dto)
		{
			var result = await _service.UpdateBillingCycle(id, dto);
			if (result == null)
				return NotFound(new { message = "Billing cycle not found" });
			return Ok(new { message = "Billing cycle updated successfully" });
		}
		// DELETE billing cycle
		[Authorize(Roles = "Admin")]
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteBillingCycle(int id)
		{
			var result = await _service.DeleteBillingCycle(id);
			if (!result)
				return NotFound(new { message = "Billing cycle not found" });
			return Ok(new { message = "Billing cycle deleted successfully" });
		}
	}
}
