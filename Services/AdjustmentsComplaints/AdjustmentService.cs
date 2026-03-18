using CustomerCareProject.Data;
using CustomerCareProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerCareProject.Services.AdjustmentsComplaints
{
	public class AdjustmentService : IAdjustmentService
	{
		private readonly CustomerCareContext _context;
		public AdjustmentService(CustomerCareContext context)
		{
			_context = context;
		}
		public async Task<IEnumerable<AdjustmentDto>> GetAdjustments()
		{
			return await _context.Adjustments
				.Select(a => new AdjustmentDto
				{
					AdjustmentId = a.AdjustmentId,
					BillId = a.BillId,
					Reason = a.Reason,
					AmountDelta = a.AmountDelta,
					ApprovedBy = a.ApprovedBy,
					Status = a.Status
				})
				.ToListAsync();
		}
		public async Task<AdjustmentDto> GetAdjustmentById(int id)
		{
			var adjustment = await _context.Adjustments.FindAsync(id);
			if (adjustment == null)
				return null;
			return new AdjustmentDto
			{
				AdjustmentId = adjustment.AdjustmentId,
				BillId = adjustment.BillId,
				Reason = adjustment.Reason,
				AmountDelta = adjustment.AmountDelta,
				ApprovedBy = adjustment.ApprovedBy,
				Status = adjustment.Status
			};
		}
		public async Task<AdjustmentDto> CreateAdjustment(AdjustmentDto dto)
		{
			var adjustment = new AdjustmentModel
			{
				BillId = dto.BillId,
				Reason = dto.Reason,
				AmountDelta = dto.AmountDelta,
				ApprovedBy = dto.ApprovedBy,
				Status = dto.Status
			};
			_context.Adjustments.Add(adjustment);
			await _context.SaveChangesAsync();
			dto.AdjustmentId = adjustment.AdjustmentId;
			return dto;
		}
		public async Task<bool> DeleteAdjustment(int id)
		{
			var adjustment = await _context.Adjustments.FindAsync(id);
			if (adjustment == null)
				return false;
			_context.Adjustments.Remove(adjustment);
			await _context.SaveChangesAsync();
			return true;
		}
		public async Task<bool> ApproveAdjustment(int id, int adminId)

		{

			var adjustment = await _context.Adjustments.FindAsync(id);

			if (adjustment == null)

				return false;

			adjustment.Status = "Approved";

			adjustment.ApprovedBy = adminId.ToString();

			await _context.SaveChangesAsync();

			return true;

		}

	}
}
