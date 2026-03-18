using CustomerCareProject.DTO;

using System.Collections.Generic;

using System.Threading.Tasks;

namespace CustomerCareProject.Services.Analytics	

{

	public interface ICustomerReportService

	{

		Task<IEnumerable<CustomerReportDto>> GetReports();

		Task<CustomerReportDto> GetReportById(int id);

		Task<CustomerReportDto> CreateReport(CustomerReportDto dto);

		Task<bool> DeleteReport(int id);

	}

}
