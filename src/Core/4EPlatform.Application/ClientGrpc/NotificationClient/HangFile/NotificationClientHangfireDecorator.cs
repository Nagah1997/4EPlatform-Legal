//using Hangfire;
//using Notification.Aggregator.Protos;
//using static _4EPlatform.Application.Helpers.Notification.NotificationService;

//namespace _4EPlatform.Application.ClientGrpc.NotificationClient.HangFile
//{
//    public class NotificationClientHangfireDecorator : INotificationClient
//    {
//        private readonly INotificationClient _innerNotificationClient;
//        private readonly IHttpContextAccessor _httpContextAccessor;
//        private readonly IBackgroundJobClient _backgroundJobClient;
//        private readonly ILogger<NotificationClientHangfireDecorator> _logger;

//        public NotificationClientHangfireDecorator(
//            INotificationClient innerNotificationClient,
//            IHttpContextAccessor httpContextAccessor,
//            IBackgroundJobClient backgroundJobClient,
//            ILogger<NotificationClientHangfireDecorator> logger)
//        {
//            _innerNotificationClient = innerNotificationClient;
//            _httpContextAccessor = httpContextAccessor;
//            _backgroundJobClient = backgroundJobClient;
//            _logger = logger;
//        }

//        public async Task SendManyNotifications(NotificationsRequest notificationsRequest)
//        {
//            await _innerNotificationClient.SendManyNotifications(notificationsRequest);
//        }

//        // ================================
//        // Single Notification
//        // ================================

//        public Task<SendDynamicNotificationsResponse> SendDynamicNotifications(NotificationsDTO dto)
//        {
//            var userId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

//            try
//            {
//                var jobId = _backgroundJobClient.Enqueue<INotificationClient>(
//                    x => x.SendDynamicNotificationsWithoudFingFire(dto, userId));

//                Console.WriteLine($"Notification job {jobId} enqueued (single) for case {dto?.CaseId}");
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Failed to enqueue notification job (single) for case {dto?.CaseId}: {ex}");
//            }

//            return Task.FromResult(new SendDynamicNotificationsResponse());
//        }

//        // ================================
//        // List Notifications
//        // ================================

//        public Task<SendDynamicNotificationsListResponse> SendDynamicNotifications(List<NotificationsDTO> dto)
//        {
//            var userId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

//            try
//            {
//                var jobId = _backgroundJobClient.Enqueue<INotificationClient>(
//                    x => x.SendDynamicNotificationsWithoudFingFire(dto, userId));

//                Console.WriteLine(
//                    $"Notification job {jobId} enqueued (list) for {dto?.Count} items");
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Failed to enqueue notification job (list) for {dto?.Count} items: {ex}");
//                Console.WriteLine($"Failed to enqueue notification job (list) for {dto?.Count} items");
//            }

//            return Task.FromResult(new SendDynamicNotificationsListResponse());
//        }

//        // ================================
//        // Explicit UserId (إرسال مباشر من غير Hangfire)
//        // ================================

//        public Task<SendDynamicNotificationsResponse> SendDynamicNotifications(NotificationsDTO dto, Guid loggedInUserId)
//        {
//            return _innerNotificationClient.SendDynamicNotifications(dto, loggedInUserId);
//        }

//        public Task<SendDynamicNotificationsListResponse> SendDynamicNotifications(List<NotificationsDTO> dto, Guid loggedInUserId)
//        {
//            return _innerNotificationClient.SendDynamicNotifications(dto, loggedInUserId);
//        }

//        // ================================
//        // Hangfire execution
//        // IMPORTANT: No Enqueue here
//        // ================================

//        public Task<SendDynamicNotificationsResponse> SendDynamicNotificationsWithoudFingFire(NotificationsDTO dto, Guid loginUserId)
//        {

//            return _innerNotificationClient.SendDynamicNotificationsWithoudFingFire(dto, loginUserId);
//        }

//        public Task<SendDynamicNotificationsListResponse> SendDynamicNotificationsWithoudFingFire(List<NotificationsDTO> dto, Guid loginUserId)
//        {
//            return _innerNotificationClient.SendDynamicNotificationsWithoudFingFire(dto, loginUserId);
//        }
//    }
//}