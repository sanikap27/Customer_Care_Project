using CustomerCareProject.Data;

using CustomerCareProject.DTO;

using CustomerCareProject.Models;
using CustomerCareProject.Services.IdentityCustomerAccess;
using Microsoft.EntityFrameworkCore;

using Microsoft.Extensions.Configuration;

using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;

using System.Security.Claims;

using System.Text;

namespace CustomerCareProject.Services

{

	public class AuthService : IAuthService

	{

		private readonly CustomerCareContext _context;

		private readonly IConfiguration _configuration;

		public AuthService(CustomerCareContext context, IConfiguration configuration)

		{

			_context = context;

			_configuration = configuration;

		}

		public async Task<string> Register(RegisterDto dto)

		{
			var existingUser = _context.Users
		   .FirstOrDefault(x => x.Email == dto.Email);

			if (existingUser != null)
			{
				return "User already exists";
			}

			var user = new UserModel

			{

				Name = dto.Name,

				Email = dto.Email,

				Phone = dto.Phone,

				Password = dto.Password,

				Role = dto.Role

			};

			_context.Users.Add(user);

			await _context.SaveChangesAsync();

			return "User registered successfully";

		}

		public async Task<string> Login(LoginDto dto)

		{

			var user = await _context.Users

				.FirstOrDefaultAsync(x => x.Email == dto.Email && x.Password == dto.Password);

			if (user == null)

				return "Invalid credentials";

			var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

			var claims = new[]

			{

				new Claim(ClaimTypes.Name, user.Email),

				new Claim(ClaimTypes.Role, user.Role),

				new Claim("UserId", user.UserId.ToString())

			};

			var tokenDescriptor = new SecurityTokenDescriptor

			{

				Subject = new ClaimsIdentity(claims),

				Expires = DateTime.UtcNow.AddHours(2),

				Issuer = _configuration["Jwt:Issuer"],

				Audience = _configuration["Jwt:Audience"],

				SigningCredentials = new SigningCredentials(

					new SymmetricSecurityKey(key),

					SecurityAlgorithms.HmacSha256Signature)

			};

			var tokenHandler = new JwtSecurityTokenHandler();

			var token = tokenHandler.CreateToken(tokenDescriptor);

			return tokenHandler.WriteToken(token);

		}

	}

}
