using CustomerCareProject.DTO;

namespace CustomerCareProject.Services.Notifications

{

	public interface INotificationService

	{

		Task<IEnumerable<NotificationDto>> GetNotifications();

		Task<IEnumerable<NotificationDto>> GetUserNotifications(int userId);

		Task<NotificationDto> CreateNotification(NotificationDto dto);

		Task<bool> UpdateNotificationStatus(int id, string status);

		Task<bool> DeleteNotification(int id);

	}

}
