using CustomerCareProject.Data;
using CustomerCareProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerCareProject.Services.CustomerAccountPremise
{
	public class ServiceAccountService : IServiceAccountService
	{
		private readonly CustomerCareContext _context;
		public ServiceAccountService(CustomerCareContext context)
		{
			_context = context;
		}
		public async Task<IEnumerable<ServiceAccountDto>> GetServiceAccounts()
		{
			return await _context.ServiceAccounts
				.Select(a => new ServiceAccountDto
				{
					ServiceAccountId = a.ServiceAccountId,
					CustomerId = a.CustomerId,
					ServiceType = a.ServiceType,
					StartDate = a.StartDate,
					EndDate = a.EndDate,
					Status = a.Status
				}).ToListAsync();
		}
		public async Task<ServiceAccountDto> GetServiceAccountById(int id)
		{
			var account = await _context.ServiceAccounts.FindAsync(id);
			if (account == null)
				return null;
			return new ServiceAccountDto
			{
				ServiceAccountId = account.ServiceAccountId,
				CustomerId = account.CustomerId,
				ServiceType = account.ServiceType,
				StartDate = account.StartDate,
				EndDate = account.EndDate,
				Status = account.Status
			};
		}
		public async Task<ServiceAccountDto> CreateServiceAccount(ServiceAccountDto dto)
		{
			var account = new ServiceAccountModel
			{
				CustomerId = dto.CustomerId,
				ServiceType = dto.ServiceType,
				StartDate = dto.StartDate,
				EndDate = dto.EndDate,
				Status = dto.Status
			};
			_context.ServiceAccounts.Add(account);
			await _context.SaveChangesAsync();
			dto.ServiceAccountId = account.ServiceAccountId;
			return dto;
		}
		public async Task<bool> DeleteServiceAccount(int id)
		{
			var account = await _context.ServiceAccounts.FindAsync(id);
			if (account == null)
				return false;
			_context.ServiceAccounts.Remove(account);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<ServiceAccountDto> UpdateServiceAccount(int id, ServiceAccountDto dto)

		{

			var account = await _context.ServiceAccounts.FindAsync(id);

			if (account == null)

				return null;

			account.CustomerId = dto.CustomerId;

			account.ServiceType = dto.ServiceType;

			account.StartDate = dto.StartDate;

			account.EndDate = dto.EndDate;

			account.Status = dto.Status;

			await _context.SaveChangesAsync();

			return dto;

		}

	}
}
