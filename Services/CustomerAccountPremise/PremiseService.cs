using CustomerCareProject.Data;
using CustomerCareProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerCareProject.Services.CustomerAccountPremise
{
	public class PremiseService : IPremiseService
	{
		private readonly CustomerCareContext _context;
		public PremiseService(CustomerCareContext context)
		{
			_context = context;
		}
		public async Task<IEnumerable<PremiseDto>> GetPremises()
		{
			return await _context.Premises
				.Select(p => new PremiseDto
				{
					PremiseId = p.PremiseId,
					Address = p.Address,
					Region = p.Region,
					MeterId = p.MeterId,
					Status = p.Status
				}).ToListAsync();
		}
		public async Task<PremiseDto> GetPremiseById(int id)
		{
			var premise = await _context.Premises.FindAsync(id);
			if (premise == null)
				return null;
			return new PremiseDto
			{
				PremiseId = premise.PremiseId,
				Address = premise.Address,
				Region = premise.Region,
				MeterId = premise.MeterId,
				Status = premise.Status
			};
		}
		public async Task<PremiseDto> CreatePremise(PremiseDto dto)
		{
			var premise = new PremiseModel
			{
				Address = dto.Address,
				Region = dto.Region,
				MeterId = dto.MeterId,
				Status = dto.Status
			};
			_context.Premises.Add(premise);
			await _context.SaveChangesAsync();
			dto.PremiseId = premise.PremiseId;
			return dto;
		}
		public async Task<PremiseDto> UpdatePremise(int id, PremiseDto dto)
		{
			var premise = await _context.Premises.FindAsync(id);
			if (premise == null)
				return null;
			premise.Address = dto.Address;
			premise.Region = dto.Region;
			premise.MeterId = dto.MeterId;
			premise.Status = dto.Status;
			await _context.SaveChangesAsync();
			return dto;
		}
		public async Task<bool> DeletePremise(int id)
		{
			var premise = await _context.Premises.FindAsync(id);
			if (premise == null)
				return false;
			_context.Premises.Remove(premise);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
