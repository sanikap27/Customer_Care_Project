using CustomerCareProject.Services.Billing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerCareProject.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BillController : ControllerBase
	{
		private readonly IBillService _service;
		public BillController(IBillService service)
		{
			_service = service;
		}
		// GET: api/Bill
		[HttpGet]
		[Authorize(Roles ="Admin,Billing")]
		public async Task<IEnumerable<BillDto>> GetBills()
		{
			return await _service.GetBills();
		}
		// GET: api/Bill/5
		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Billing,Customer")]
		public async Task<BillDto> GetBillById(int id)
		{
			return await _service.GetBillById(id);
		}
		// POST: api/Bill
	
		[HttpPost]
		[Authorize(Roles = "Billing")]
		public async Task<BillDto> CreateBill(BillDto dto)
		{
			return await _service.CreateBill(dto);
		}
		// DELETE: api/Bill/5
		// DELETE BILL
		// DELETE: api/Bill/5
		[Authorize(Roles = "Billing")]
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteBill(int id)
		{
			var result = await _service.DeleteBill(id);
			if (!result)
			{
				return NotFound(new { message = "Bill not found" });
			}
			return Ok(new { message = "Bill deleted successfully" });
		}


	

		// Only Billing team can update bill

		[Authorize(Roles = "Billing")]

		[HttpPut("{id}")]

		public async Task<IActionResult> UpdateBill(int id, BillDto dto)

		{

			var result = await _service.UpdateBill(id, dto);

			if (result == null)

				return NotFound("Bill not found");

			return Ok("Bill updated successfully");

		}

	}
}
