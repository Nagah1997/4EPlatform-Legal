using Notification.Aggregator.Protos;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.IClientGrpc.NotificationClient
{
    public interface INotificationClient
    {
        Task SendManyNotifications(NotificationsRequest notificationsRequest);


        //Task<SendDynamicNotificationsResponse> SendDynamicNotifications(NotificationsDTO DTO);
        //Task<SendDynamicNotificationsListResponse> SendDynamicNotifications(List<NotificationsDTO> DTO);

        Task<SendDynamicNotificationsResponse> SendDynamicNotifications(NotificationsDTO DTO, Guid loginUserId);
        Task<SendDynamicNotificationsListResponse> SendDynamicNotifications(List<NotificationsDTO> DTO, Guid loginUserId);

        //[AutomaticRetry(Attempts = 5, DelaysInSeconds = new[] { 10, 30, 60, 120, 300 })]
      //  Task<SendDynamicNotificationsResponse> SendDynamicNotificationsWithoudFingFire(NotificationsDTO DTO, Guid loginUserId);

        //[AutomaticRetry(Attempts = 5, DelaysInSeconds = new[] { 10, 30, 60, 120, 300 })]
       // Task<SendDynamicNotificationsListResponse> SendDynamicNotificationsWithoudFingFire(List<NotificationsDTO> DTO, Guid loginUserId);
    }
}