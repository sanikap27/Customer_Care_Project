using CustomerCareProject.DTO;

namespace CustomerCareProject.Services.IdentityCustomerAccess
{
	public interface IAuthService
	{
		Task<string> Register(RegisterDto dto);
		Task<string> Login(LoginDto dto);
	}
}
