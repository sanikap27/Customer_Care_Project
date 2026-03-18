
namespace CustomerCareProject.Services.ServiceOrdersRequests
{
	public interface IServiceOrderService
	{
		Task<IEnumerable<ServiceOrderDto>> GetOrders();
		Task<ServiceOrderDto> GetOrderById(int id);
		Task<ServiceOrderDto> CreateOrder(ServiceOrderDto dto);
		Task<ServiceOrderDto> UpdateOrder(int id, ServiceOrderDto dto);
		Task<bool> DeleteOrder(int id);
	}
}
