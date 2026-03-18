namespace CustomerCareProject.Services.Billing
{
	public interface IBillingCycleService

	{
		Task<IEnumerable<BillingCycleDto>> GetBillingCycles();
		Task<BillingCycleDto> GetBillingCycleById(int id);
		Task<BillingCycleDto> CreateBillingCycle(BillingCycleDto dto);
		Task<bool> DeleteBillingCycle(int id);

		Task<BillingCycleDto> UpdateBillingCycle	(int id, BillingCycleDto dto);

	}
}
