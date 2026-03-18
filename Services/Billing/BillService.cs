using CustomerCareProject.Data;
using CustomerCareProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerCareProject.Services.Billing
{
	public class BillService : IBillService
	{
		private readonly CustomerCareContext _context;
		public BillService(CustomerCareContext context)
		{
			_context = context;
		}
		public async Task<IEnumerable<BillDto>> GetBills()
		{
			return await _context.Bills
				.Select(b => new BillDto
				{
					BillId = b.BillId,
					ServiceAccountId = b.ServiceAccountId,
					BillingCycleId = b.BillingCycleId,
					Amount = b.Amount,
					DueDate = b.DueDate,
					Status = b.Status
				})
				.ToListAsync();
		}
		public async Task<BillDto> GetBillById(int id)
		{
			var bill = await _context.Bills.FindAsync(id);
			if (bill == null)
				return null;
			return new BillDto
			{
				BillId = bill.BillId,
				ServiceAccountId = bill.ServiceAccountId,
				BillingCycleId = bill.BillingCycleId,
				Amount = bill.Amount,
				DueDate = bill.DueDate,
				Status = bill.Status
			};
		}
		public async Task<BillDto> CreateBill(BillDto dto)
		{
			var bill = new BillModel
			{
				ServiceAccountId = dto.ServiceAccountId,
				BillingCycleId = dto.BillingCycleId,
				Amount = dto.Amount,
				DueDate = dto.DueDate,
				Status = dto.Status
			};
			_context.Bills.Add(bill);
			await _context.SaveChangesAsync();
			dto.BillId = bill.BillId;
			return dto;
		}
		public async Task<bool> DeleteBill(int id)
		{
			var bill = await _context.Bills.FindAsync(id);
			if (bill == null)
				return false;
			_context.Bills.Remove(bill);
			await _context.SaveChangesAsync();
			return true;
		}
		public async Task<BillDto> UpdateBill(int id, BillDto dto)

		{

			var bill = await _context.Bills.FindAsync(id);

			if (bill == null)

				return null;

			bill.ServiceAccountId = dto.ServiceAccountId;

			bill.BillingCycleId = dto.BillingCycleId;

			bill.Amount = dto.Amount;

			bill.DueDate = dto.DueDate;

			bill.Status = dto.Status;

			await _context.SaveChangesAsync();

			return new BillDto

			{

				BillId = bill.BillId,

				ServiceAccountId = bill.ServiceAccountId,

				BillingCycleId = bill.BillingCycleId,

				Amount = bill.Amount,

				DueDate = bill.DueDate,

				Status = bill.Status

			};

		}

	}
}
