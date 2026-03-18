using CustomerCareProject.Data;
using Microsoft.EntityFrameworkCore;
using CustomerCareProject.DTO;
using CustomerCareProject.Models;

namespace CustomerCareProject.Services.AdjustmentsComplaints
{
	public class ComplaintService : IComplaintService
	{
		private readonly CustomerCareContext _context;
		public ComplaintService(CustomerCareContext context)
		{
			_context = context;
		}
		public async Task<IEnumerable<ComplaintDto>> GetComplaints()
		{
			return await _context.Complaints
				.Select(c => new ComplaintDto
				{
					ComplaintId = c.ComplaintId,
					CustomerId = c.CustomerId,
					Description = c.Description,
					Status = c.Status,
					LoggedDate = c.LoggedDate
				})
				.ToListAsync();
		}
		public async Task<ComplaintDto> GetComplaintById(int id)
		{
			var complaint = await _context.Complaints.FindAsync(id);
			if (complaint == null)
				return null;
			return new ComplaintDto
			{
				ComplaintId = complaint.ComplaintId,
				CustomerId = complaint.CustomerId,
				Description = complaint.Description,
				Status = complaint.Status,
				LoggedDate = complaint.LoggedDate
			};
		}
		public async Task<ComplaintDto> CreateComplaint(ComplaintDto dto)
		{
			var complaint = new ComplaintModel
			{
				CustomerId = dto.CustomerId,
				Category=dto.Category,
				Description = dto.Description,
				Status = dto.Status,
				LoggedDate = dto.LoggedDate

			};
			_context.Complaints.Add(complaint);
			await _context.SaveChangesAsync();
			dto.ComplaintId = complaint.ComplaintId;
			return dto;
		}
		public async Task<bool> DeleteComplaint(int id)
		{
			var complaint = await _context.Complaints.FindAsync(id);
			if (complaint == null)
				return false;
			_context.Complaints.Remove(complaint);
			await _context.SaveChangesAsync();
			return true;
		}
		public async Task<bool> UpdateComplaintStatus(int id, string status)

		{

			var complaint = await _context.Complaints.FindAsync(id);

			if (complaint == null)

				return false;

			complaint.Status = status;

			await _context.SaveChangesAsync();

			return true;

		}

	}
}
