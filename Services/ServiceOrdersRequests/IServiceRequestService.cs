namespace CustomerCareProject.Services.ServiceOrdersRequests
{
	public interface IServiceRequestService
	{
		Task<IEnumerable<ServiceRequestDto>> GetRequests();
		Task<ServiceRequestDto> GetRequestById(int id);
		Task<ServiceRequestDto> CreateRequest(ServiceRequestDto dto);
		Task<ServiceRequestDto> UpdateRequest(int id, ServiceRequestDto dto);
		Task<bool> DeleteRequest(int id);
	}
}
