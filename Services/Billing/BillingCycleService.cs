using CustomerCareProject.Data;
using CustomerCareProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerCareProject.Services.Billing
{
	public class BillingCycleService : IBillingCycleService
	{
		private readonly CustomerCareContext _context;
		public BillingCycleService(CustomerCareContext context)
		{
			_context = context;
		}
		public async Task<IEnumerable<BillingCycleDto>> GetBillingCycles()
		{
			return await _context.BillingCycles
				.Select(b => new BillingCycleDto
				{
					BillingCycleID = b.BillingCycleID,
					ServiceType = b.ServiceType,
					PeriodStart = b.PeriodStart,
					PeriodEnd = b.PeriodEnd,
					BillDate = b.BillDate,
					Status = b.Status
				})
				.ToListAsync();
		}
		public async Task<BillingCycleDto> GetBillingCycleById(int id)
		{
			var cycle = await _context.BillingCycles.FindAsync(id);
			if (cycle == null)
				return null;
			return new BillingCycleDto
			{
				BillingCycleID = cycle.BillingCycleID,
				ServiceType = cycle.ServiceType,
				PeriodStart = cycle.PeriodStart,
				PeriodEnd = cycle.PeriodEnd,
				BillDate = cycle.BillDate,
				Status = cycle.Status
			};
		}
		public async Task<BillingCycleDto> CreateBillingCycle(BillingCycleDto dto)
		{
			var cycle = new BillingCycleModel
			{
				ServiceType = dto.ServiceType,
				PeriodStart = dto.PeriodStart,
				PeriodEnd = dto.PeriodEnd,
				BillDate = dto.BillDate,
				Status = dto.Status
			};
			_context.BillingCycles.Add(cycle);
			await _context.SaveChangesAsync();
			dto.BillingCycleID = cycle.BillingCycleID;
			return dto;
		}
		public async Task<bool> DeleteBillingCycle(int id)
		{
			var cycle = await _context.BillingCycles.FindAsync(id);
			if (cycle == null)
				return false;
			_context.BillingCycles.Remove(cycle);
			await _context.SaveChangesAsync();
			return true;
		}
		public async Task<BillingCycleDto> UpdateBillingCycle(int id, BillingCycleDto dto)

		{

			var cycle = await _context.BillingCycles.FindAsync(id);

			if (cycle == null)

				return null;

			cycle.ServiceType = dto.ServiceType;

			cycle.PeriodStart = dto.PeriodStart;

			cycle.PeriodEnd = dto.PeriodEnd;

			cycle.BillDate = dto.BillDate;

			cycle.Status = dto.Status;

			await _context.SaveChangesAsync();

			return new BillingCycleDto

			{

				BillingCycleID = cycle.BillingCycleID,

				ServiceType = cycle.ServiceType,

				PeriodStart = cycle.PeriodStart,

				PeriodEnd = cycle.PeriodEnd,

				BillDate = cycle.BillDate,

				Status = cycle.Status

			};

		}



	}
}
