using CustomerCareProject.Data;
using CustomerCareProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerCareProject.Services.CustomerAccountPremise
{
	public class CustomerService : ICustomerService
	{
		private readonly CustomerCareContext _context;
		public CustomerService(CustomerCareContext context)
		{
			_context = context;
		}
		public async Task<IEnumerable<CustomerDto>> GetCustomers()
		{
			return await _context.Customers
				.Select(c => new CustomerDto
				{
					CustomerId = c.CustomerId,
					UserId = c.UserId,
					CustomerType = c.CustomerType,
					ContactInfo = c.ContactInfo,
					Status = c.Status
				}).ToListAsync();
		}
		public async Task<CustomerDto> GetCustomerById(int id)
		{
			var customer = await _context.Customers.FindAsync(id);
			if (customer == null) return null;
			return new CustomerDto
			{
				CustomerId = customer.CustomerId,
				UserId = customer.UserId,
				CustomerType = customer.CustomerType,
				ContactInfo = customer.ContactInfo,
				Status = customer.Status
			};
		}
		public async Task<CustomerDto> AddCustomer(CustomerDto dto)
		{
			var customer = new CustomerModel
			{
				UserId = dto.UserId,
				CustomerType = dto.CustomerType,
				ContactInfo = dto.ContactInfo,
				Status = dto.Status
			};
			_context.Customers.Add(customer);
			await _context.SaveChangesAsync();
			dto.CustomerId = customer.CustomerId;
			return dto;
		}


	public async Task<CustomerDto> UpdateCustomer(int id, CustomerDto dto)
		{
			var customer = await _context.Customers.FindAsync(id);

			if (customer == null)
				return null;

			customer.CustomerType = dto.CustomerType;
			customer.ContactInfo = dto.ContactInfo;
			customer.Status = dto.Status;

			await _context.SaveChangesAsync();

			return dto;
		}

		public async Task<bool> DeleteCustomer(int id)
		{
			var customer = await _context.Customers.FindAsync(id);

			if (customer == null)
				return false;

			_context.Customers.Remove(customer);
			await _context.SaveChangesAsync();

			return true;
		}

		Task<CustomerDto> ICustomerService.DeleteCustomer(int id)
		{
			throw new NotImplementedException();
		}
	}
}
