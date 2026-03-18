using CustomerCareProject.Services.Analytics;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

namespace CustomerCareProject.Controllers

{

	[Route("api/[controller]")]

	[ApiController]

	public class CustomerReportController : ControllerBase

	{

		private readonly ICustomerReportService _service;

		public CustomerReportController(ICustomerReportService service)

		{

			_service = service;

		}

		// GET: api/CustomerReport

		[HttpGet]

		[Authorize(Roles = "Admin,Billing")]

		public async Task<IActionResult> GetReports()

		{

			var reports = await _service.GetReports();

			return Ok(reports);

		}

		// GET: api/CustomerReport/5

		[HttpGet("{id}")]

		[Authorize(Roles = "Admin,Billing")]

		public async Task<IActionResult> GetReportById(int id)

		{

			var report = await _service.GetReportById(id);

			if (report == null)

			{

				return NotFound(new

				{

					message = "Report not found"

				});

			}

			return Ok(report);

		}

		// POST: api/CustomerReport

		[HttpPost]

		[Authorize(Roles = "Admin")]

		public async Task<IActionResult> CreateReport(CustomerReportDto dto)

		{

			var result = await _service.CreateReport(dto);

			return Ok(new

			{

				message = "Report generated successfully",

				data = result

			});

		}

		// DELETE: api/CustomerReport/5

		[HttpDelete("{id}")]

		[Authorize(Roles = "Admin")]

		public async Task<IActionResult> DeleteReport(int id)

		{

			var result = await _service.DeleteReport(id);

			if (!result)

			{

				return NotFound(new

				{

					message = "Report not found"

				});

			}

			return Ok(new

			{

				message = "Report deleted successfully"

			});

		}

	}

}
