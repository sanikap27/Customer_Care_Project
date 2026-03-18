namespace CustomerCareProject.Services.CustomerAccountPremise
{
	public interface ICustomerService
	{
		Task<IEnumerable<CustomerDto>> GetCustomers();
		Task<CustomerDto> GetCustomerById(int id);
		Task<CustomerDto> AddCustomer(CustomerDto dto);
		Task<CustomerDto> UpdateCustomer(int id,CustomerDto dto);

		Task<CustomerDto> DeleteCustomer(int id);  


	}
}
