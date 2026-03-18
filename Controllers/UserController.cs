using CustomerCareProject.DTO;
using CustomerCareProject.Services.IdentityCustomerAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerCareProject.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize(Roles = "Admin")]
	
	
	public class UserController : ControllerBase
	{
		private readonly IUserService _service;
		public UserController(IUserService service)
		{
			_service = service;
		}
		// GET: api/User
		[HttpGet]
		public async Task<IEnumerable<UserDto>> GetUsers()
		{
			return await _service.GetUsers();
		}
		// GET: api/User/5
		[HttpGet("{id}")]

		public async Task<UserDto> GetUserById(int id)
		{
			return await _service.GetUserById(id);
		}
		// POST: api/User
		[HttpPost]
		public async Task<UserDto> AddUser(UserDto dto)
		{
			return await _service.AddUser(dto);
		}
		// PUT: api/User/5
		[HttpPut("{id}")]
		public async Task<UserDto> UpdateUser(int id, UserDto dto)
		{
			return await _service.UpdateUser(id, dto);
		}
		// DELETE: api/User/5
		[HttpDelete("{id}")]
		public async Task<bool> DeleteUser(int id)
		{
			return await _service.DeleteUser(id);
		}
	}
}
