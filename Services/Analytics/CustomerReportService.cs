using CustomerCareProject.Data;

using CustomerCareProject.DTO;

using CustomerCareProject.Models;

using Microsoft.EntityFrameworkCore;

namespace CustomerCareProject.Services.Analytics	

{

	public class CustomerReportService : ICustomerReportService

	{

		private readonly CustomerCareContext _context;

		public CustomerReportService(CustomerCareContext context)

		{

			_context = context;

		}

		// GET ALL REPORTS

		public async Task<IEnumerable<CustomerReportDto>> GetReports()

		{

			return await _context.CustomerReports

				.Select(r => new CustomerReportDto

				{

					CustomerReportId = r.CustomerReportId,

					Scope = r.Scope,

					Metrics = r.Metrics,

					GeneratedDate = r.GeneratedDate

				})

				.ToListAsync();

		}

		// GET REPORT BY ID

		public async Task<CustomerReportDto> GetReportById(int id)

		{

			var report = await _context.CustomerReports.FindAsync(id);

			if (report == null)

				return null;

			return new CustomerReportDto

			{

				CustomerReportId = report.CustomerReportId,

				Scope = report.Scope,

				Metrics = report.Metrics,

				GeneratedDate = report.GeneratedDate

			};

		}

		// CREATE REPORT

		public async Task<CustomerReportDto> CreateReport(CustomerReportDto dto)

		{

			var report = new CustomerReportModel

			{

				Scope = dto.Scope,

				Metrics = dto.Metrics,

				GeneratedDate = dto.GeneratedDate

			};

			_context.CustomerReports.Add(report);

			await _context.SaveChangesAsync();

			dto.CustomerReportId = report.CustomerReportId;

			return dto;

		}

		// DELETE REPORT

		public async Task<bool> DeleteReport(int id)

		{

			var report = await _context.CustomerReports.FindAsync(id);

			if (report == null)

				return false;

			_context.CustomerReports.Remove(report);

			await _context.SaveChangesAsync();

			return true;

		}

	}

}
