using Microsoft.EntityFrameworkCore;
using CustomerCareProject.Services;
using CustomerCareProject.Data;
using CustomerCareProject.Models;



namespace CustomerCareProject.Services.IdentityCustomerAccess
{
	public class UserService : IUserService
	{
		private readonly CustomerCareContext _context;
		public UserService(CustomerCareContext context)
		{
			_context = context;
		}
		public async Task<IEnumerable<UserDto>> GetUsers()
		{
			return await _context.Users
				.Select(u => new UserDto
				{
					UserId = u.UserId,
					Name = u.Name,
					Role = u.Role,
					Email = u.Email,
					Phone = u.Phone
				}).ToListAsync();
		}
		public async Task<UserDto> GetUserById(int id)
		{
			var user = await _context.Users.FindAsync(id);
			if (user == null) return null;
			return new UserDto
			{
				UserId = user.UserId,
				Name = user.Name,
				Role = user.Role,
				Email = user.Email,
				Phone = user.Phone
			};
		}
		public async Task<UserDto> AddUser(UserDto dto)
		{
			var user = new UserModel
			{
				Name = dto.Name,
				Role = dto.Role,
				Email = dto.Email,
				Phone = dto.Phone
			};
			_context.Users.Add(user);
			await _context.SaveChangesAsync();
			dto.UserId = user.UserId;
			return dto;
		}
		public async Task<UserDto> UpdateUser(int id, UserDto dto)
		{
			var user = await _context.Users.FindAsync(id);
			if (user == null) return null;
			user.Name = dto.Name;
			user.Role = dto.Role;
			user.Email = dto.Email;
			user.Phone = dto.Phone;
			await _context.SaveChangesAsync();
			return dto;
		}
		public async Task<bool> DeleteUser(int id)
		{
			var user = await _context.Users.FindAsync(id);
			if (user == null) return false;
			_context.Users.Remove(user);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
