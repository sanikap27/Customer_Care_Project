namespace CustomerCareProject.Services.Billing
{
	public interface IBillService
	{
		Task<IEnumerable<BillDto>> GetBills();
		Task<BillDto> GetBillById(int id);
		Task<BillDto> CreateBill(BillDto dto);
		Task<bool> DeleteBill(int id);
		Task<BillDto?> UpdateBill(int id, BillDto dto);
	}
}
