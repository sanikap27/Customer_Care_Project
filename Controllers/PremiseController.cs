using CustomerCareProject.Services.CustomerAccountPremise;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerCareProject.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PremiseController : ControllerBase
	{
		private readonly IPremiseService _service;
		public PremiseController(IPremiseService service)
		{
			_service = service;
		}
		// GET: api/Premise
		[HttpGet]
		[Authorize(Roles = "Admin,Agent")]
		public async Task<IEnumerable<PremiseDto>> GetPremises()
		{
			return await _service.GetPremises();
		}
		// GET: api/Premise/5
		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Agent")]
		public async Task<PremiseDto> GetPremiseById(int id)
		{
			return await _service.GetPremiseById(id);
		}
		// POST: api/Premise
		[HttpPost]
		[Authorize(Roles = "Admin")]
		public async Task<PremiseDto> CreatePremise(PremiseDto dto)
		{
			return await _service.CreatePremise(dto);
		}
		// PUT: api/Premise/5
		
		[HttpPut("{id}")]

		[Authorize(Roles = "Admin")]

		public async Task<IActionResult> UpdatePremise(int id, PremiseDto dto)

		{

			var result = await _service.UpdatePremise(id, dto);

			if (result == null)

				return NotFound("Premise not found");

			return Ok("Premise updated successfully");

		}



		// DELETE: api/Premise/5
		[HttpDelete("{id}")]

		[Authorize(Roles = "Admin")]

		public async Task<IActionResult> DeletePremise(int id)

		{

			var result = await _service.DeletePremise(id);

			if (!result)

				return NotFound(new { message = "Premise not found" });

			return Ok(new { message = "Premise deleted successfully" });

		}





	}
}
