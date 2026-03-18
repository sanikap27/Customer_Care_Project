namespace CustomerCareProject.Services.IdentityCustomerAccess
{
	public interface IUserService
	{
		Task<IEnumerable<UserDto>> GetUsers();
		Task<UserDto> GetUserById(int id);
		Task<UserDto> AddUser(UserDto dto);
		Task<UserDto> UpdateUser(int id, UserDto dto);
		Task<bool> DeleteUser(int id);
	}
}
