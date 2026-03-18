using CustomerCareProject.DTO;

using CustomerCareProject.Services;
using CustomerCareProject.Services.IdentityCustomerAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CustomerCareProject.Controllers

{

	[ApiController]

	[Route("api/[controller]")]

	public class AuthController : ControllerBase

	{

		private readonly IAuthService _service;

		public AuthController(IAuthService service)

		{

			_service = service;

		}

		[HttpPost("register")]

		public async Task<IActionResult> Register(RegisterDto dto)

		{

			var result = await _service.Register(dto);

			return Ok(result);

		}

		[HttpPost("login")]

		public async Task<IActionResult> Login(LoginDto dto)

		{

			var token = await _service.Login(dto);

			if (token == "Invalid credentials")

				return Unauthorized(token);

			return Ok(new { Token = token });

		}

		[HttpGet("AdminRole")]

		[Authorize(Roles ="Admin")]

		public IActionResult AdminRole()

		{

			return Ok("Admin login successfull");

		}


		[HttpGet("CustomerRole")]

		[Authorize(Roles = "Customer")]

		public IActionResult CustomerRole()

		{

			return Ok("Customer login successfull");

		}


		[HttpGet("AgentRole")]

		[Authorize(Roles = "Agent")]

		public IActionResult AgentRole()

		{

			return Ok("Agent login successfull");

		}

		[HttpGet("BillingRole")]

		[Authorize(Roles = "Billing")]

		public IActionResult BillingRole()

		{

			return Ok("Billing login successfull");

		}

	}

}
