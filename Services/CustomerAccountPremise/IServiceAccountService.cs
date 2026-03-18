namespace CustomerCareProject.Services.CustomerAccountPremise
{
	public interface IServiceAccountService
	{
		Task<IEnumerable<ServiceAccountDto>> GetServiceAccounts();
		Task<ServiceAccountDto> GetServiceAccountById(int id);
		Task<ServiceAccountDto> CreateServiceAccount(ServiceAccountDto dto);
		Task<bool> DeleteServiceAccount(int id);
		Task<ServiceAccountDto> UpdateServiceAccount(int id, ServiceAccountDto dto);
	}
}
