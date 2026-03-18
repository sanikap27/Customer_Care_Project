using CustomerCareProject.DTO;
using CustomerCareProject.Services.AdjustmentsComplaints;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

namespace CustomerCareProject.Controllers

{

	[Route("api/[controller]")]

	[ApiController]

	public class ComplaintController : ControllerBase

	{

		private readonly IComplaintService _service;

		public ComplaintController(IComplaintService service)

		{

			_service = service;

		}

		// GET: api/Complaint

		[HttpGet]

		[Authorize(Roles = "Admin,Agent")]

		public async Task<IActionResult> GetComplaints()

		{

			var complaints = await _service.GetComplaints();

			return Ok(complaints);

		}

		// GET: api/Complaint/5

		[HttpGet("{id}")]

		[Authorize(Roles = "Admin,Agent,Customer")]

		public async Task<IActionResult> GetComplaintById(int id)

		{

			var complaint = await _service.GetComplaintById(id);

			if (complaint == null)

			{

				return NotFound(new

				{

					message = "Complaint not found"

				});

			}

			return Ok(complaint);

		}

		// POST: api/Complaint

		[HttpPost]

		[Authorize(Roles = "Customer")]

		public async Task<IActionResult> CreateComplaint(ComplaintDto dto)

		{

			var result = await _service.CreateComplaint(dto);

			return Ok(new

			{

				message = "Complaint created successfully",

				data = result

			});

		}

		// PUT: api/Complaint/status/5

		[HttpPut("status/{id}")]

		[Authorize(Roles = "Admin,Agent")]

		public async Task<IActionResult> UpdateComplaintStatus(int id, string status)

		{

			var result = await _service.UpdateComplaintStatus(id, status);

			if (!result)

			{

				return NotFound(new

				{

					message = "Complaint not found"

				});

			}

			return Ok(new

			{

				message = "Complaint status updated successfully"

			});

		}

		// DELETE: api/Complaint/5

		[HttpDelete("{id}")]

		[Authorize(Roles = "Admin")]

		public async Task<IActionResult> DeleteComplaint(int id)

		{

			var result = await _service.DeleteComplaint(id);

			if (!result)

			{

				return NotFound(new

				{

					message = "Complaint not found"

				});

			}

			return Ok(new

			{

				message = "Complaint deleted successfully"

			});

		}

	}

}
