using CustomerCareProject.DTO;
namespace CustomerCareProject.Services.AdjustmentsComplaints
{
	public interface IComplaintService
	{
		Task<IEnumerable<ComplaintDto>> GetComplaints();
		Task<ComplaintDto> GetComplaintById(int id);
		Task<ComplaintDto> CreateComplaint(ComplaintDto dto);
		Task<bool> DeleteComplaint(int id);
		Task<bool> UpdateComplaintStatus(int id, string status);
	}
}
