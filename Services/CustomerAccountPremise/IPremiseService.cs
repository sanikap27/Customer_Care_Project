
namespace CustomerCareProject.Services.CustomerAccountPremise
{
	public interface IPremiseService
	{
		Task<IEnumerable<PremiseDto>> GetPremises();
		Task<PremiseDto> GetPremiseById(int id);
		Task<PremiseDto> CreatePremise(PremiseDto premiseDto);
		Task<PremiseDto> UpdatePremise(int id, PremiseDto premiseDto);
		Task<bool> DeletePremise(int id);
	}
}
