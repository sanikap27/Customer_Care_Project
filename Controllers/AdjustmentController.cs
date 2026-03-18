using CustomerCareProject.Services.AdjustmentsComplaints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerCareProject.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AdjustmentController : ControllerBase
	{
		private readonly IAdjustmentService _service;
		public AdjustmentController(IAdjustmentService service)
		{
			_service = service;
		}
		// GET: api/Adjustment
		[HttpGet]
		[Authorize(Roles ="Admin,Billing")]
		public async Task<IEnumerable<AdjustmentDto>> GetAdjustments()
		{
			return await _service.GetAdjustments();
		}
		// GET: api/Adjustment/5
		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Billing")]
		public async Task<AdjustmentDto> GetAdjustmentById(int id)
		{
			return await _service.GetAdjustmentById(id);
		}
		// POST: api/Adjustment
		[HttpPost]
		[Authorize(Roles = "Admin")]
		public async Task<AdjustmentDto> CreateAdjustment(AdjustmentDto dto)
		{
			return await _service.CreateAdjustment(dto);
		}



		// PUT: api/Adjustment/approve/5

		[HttpPut("approve/{id}")]

		[Authorize(Roles = "Admin")]

		public async Task<IActionResult> ApproveAdjustment(int id, int adminId)

		{

			var result = await _service.ApproveAdjustment(id, adminId);

			if (!result)

				return NotFound(new { message = "Adjustment not found" });

			return Ok(new { message = "Adjustment approved successfully" });

		}


		// DELETE adjustment

		[Authorize(Roles = "Admin")]

		[HttpDelete("{id}")]

		public async Task<IActionResult> DeleteAdjustment(int id)

		{

			var result = await _service.DeleteAdjustment(id);

			if (!result)

				return NotFound(new { message = "Adjustment not found" });

			return Ok(new { message = "Adjustment deleted successfully" });

		}

	



	}

}

