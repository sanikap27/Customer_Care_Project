using CustomerCareProject.DTO;
using CustomerCareProject.Services.CustomerAccountPremise;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace CustomerCareProject.Controllers
{
	
	[Route("api/[controller]")]
	[ApiController]
	
	public class CustomerController : ControllerBase
	{
		private readonly ICustomerService _service;
		public CustomerController(ICustomerService service)
		{
			_service = service;
		}
		// GET: api/Customer
		[HttpGet]

		[Authorize(Roles = "Admin,Agent")]

		public async Task<IEnumerable<CustomerDto>> GetCustomers()
		{
			return await _service.GetCustomers();
		}
		// GET: api/Customer/5

		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Agent")]
		public async Task<CustomerDto> GetCustomerById(int id)
		{
			return await _service.GetCustomerById(id);
		}
		// POST: api/Customer

		[HttpPost]
		[Authorize(Roles = "Admin,Agent")]

		public async Task<CustomerDto> AddCustomer(CustomerDto dto)
		{
			return await _service.AddCustomer(dto);
		}

		// PUT: api/Customer/5
		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Agent")]
		public async Task<CustomerDto> UpdateCustomer(int id, CustomerDto dto)
		{
			return await _service.UpdateCustomer(id, dto);
		}





		// DELETE: api/Customer/5
		[HttpDelete("{id}")]

		[Authorize(Roles = "Admin")]

		public async Task<IActionResult> DeleteCustomer(int id)

		{

			try

			{

				await _service.DeleteCustomer(id);

				return Ok("Customer Deleted");

			}

			catch (Exception ex)

			{

				return BadRequest(ex.Message);

			}

		}


		// GET: api/Customer/profile
		[HttpGet("profile")]
		[Authorize(Roles = "Customer")]
		public IActionResult GetMyProfile()
		{
			return Ok("Customer Profile");
		}

	}
}
