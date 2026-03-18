namespace CustomerCareProject.Services.AdjustmentsComplaints
{
	public interface IAdjustmentService
	{
		Task<IEnumerable<AdjustmentDto>> GetAdjustments();
		Task<AdjustmentDto> GetAdjustmentById(int id);
		Task<AdjustmentDto> CreateAdjustment(AdjustmentDto dto);
		Task<bool> DeleteAdjustment(int id);
		Task<bool> ApproveAdjustment(int id, int adminId);
	}
}
