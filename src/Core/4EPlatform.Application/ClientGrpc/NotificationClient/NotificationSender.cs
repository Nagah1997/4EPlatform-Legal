using ControlPanel.UserManagement.Protos;
using Notification.Aggregator.Protos;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.ClientGrpc.NotificationClient
{
    /// <summary>
    /// Does the actual sending to the notification service. Used by <see cref="NotificationBackgroundService"/>,
    /// so it doesn't depend on HttpContext; the sender is passed in instead.
    /// </summary>
    public class NotificationSender
    {
        private const int WorkspaceKey = 2002;
        private static readonly TimeSpan GrpcTimeout = TimeSpan.FromSeconds(15);

        private readonly ILogger<NotificationSender> _logger;
        private readonly ReceivedNotificationServices.ReceivedNotificationServicesClient _notificationClient;
        private readonly IUserClient _userClient;

        public NotificationSender(
            ILogger<NotificationSender> logger,
            ReceivedNotificationServices.ReceivedNotificationServicesClient notificationClient,
            IUserClient userClient)
        {
            _logger = logger;
            _notificationClient = notificationClient;
            _userClient = userClient;
        }

        /// <summary>
        /// Sends one notification. Failures are logged and never thrown,
        /// so a notification can never break the main operation.
        /// </summary>
        public async System.Threading.Tasks.Task Send(NotificationsDTO dto, Guid senderId)
        {
            try
            {
                var users = await _userClient.GetUsersByIds(dto.Receivers.ToList());
                if (users.Count == 0)
                {
                    _logger.LogWarning("Notification skipped, no receivers. ActionType: {ActionType}", dto.ActionType);
                    return;
                }

                var request = BuildRequest(dto, senderId, users);
                await _notificationClient.SendDynamicNotificationsAsync(
                    request, deadline: DateTime.UtcNow.Add(GrpcTimeout));

                _logger.LogInformation("Notification sent. ActionType: {ActionType}, Receivers: {Receivers}",
                    dto.ActionType, users.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while sending notification. ActionType: {ActionType}", dto.ActionType);
            }
        }

        /// <summary>
        /// Sends a batch of notifications in one gRPC call.
        /// </summary>
        public async System.Threading.Tasks.Task SendList(IReadOnlyCollection<NotificationsDTO> dtos, Guid senderId)
        {
            try
            {
                if (dtos == null || dtos.Count == 0)
                    return;

                var ids = dtos.SelectMany(d => d.Receivers).Distinct().ToList();
                var users = await _userClient.GetUsersByIds(ids);
                if (users.Count == 0)
                {
                    _logger.LogWarning("Batch skipped, no receivers. Count: {Count}", dtos.Count);
                    return;
                }

                var usersById = users
                    .Where(u => !string.IsNullOrWhiteSpace(u.UserId))
                    .GroupBy(u => u.UserId.Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

                var list = new SendDynamicNotificationsListRequest();
                foreach (var dto in dtos)
                {
                    var receivers = dto.Receivers
                        .Where(id => !string.IsNullOrWhiteSpace(id))
                        .Select(id => id.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .Where(usersById.ContainsKey)
                        .Select(id => usersById[id])
                        .ToList();

                    if (receivers.Count > 0)
                        list.Requests.Add(BuildRequest(dto, senderId, receivers));
                }

                if (list.Requests.Count == 0)
                    return;

                var response = await _notificationClient.SendDynamicNotificationsListAsync(
                    list, deadline: DateTime.UtcNow.Add(GrpcTimeout));

                _logger.LogInformation(
                    "Batch done. Requested: {Requested}, Sent: {Sent}, Failed: {Failed}",
                    dtos.Count, response.SuccessCount, response.FailureCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while sending batch notifications.");
            }
        }

        private static SendDynamicNotificationsRequest BuildRequest(
            NotificationsDTO item, Guid senderId, IEnumerable<ResponseGetUserById> users)
        {
            var request = new SendDynamicNotificationsRequest
            {
                SenderId = senderId.ToString(),
                CardType = (int)CardType.Litigation,
                ActionUrl = NotificationHelper.GetActionUrl(item.ActionType, item.CaseId, item.TeamMemberType),
                ReportTitle = NotificationHelper.GetReportTitle(item.ActionType, item.TeamMemberType),
                WorkspaceKey = WorkspaceKey,
                ActionType = (int)item.ActionType,
                SendSignalR = true,
                Date = DateTime.Now.ToString("O"),
            };

            request.Receivers.AddRange(users.Select(u => new ReceiversProto
            {
                ReceiverId = u.UserId,
                ReceiverEmail = u.Email ?? string.Empty
            }));

            request.DynamicFields.AddRange((item.DynamicFields ?? new()).Select(x => new DynamicFieldProto
            {
                FieldTitle = x.FieldTitle ?? string.Empty,
                FieldValue = x.FieldValue ?? string.Empty
            }));

            return request;
        }
    }
}