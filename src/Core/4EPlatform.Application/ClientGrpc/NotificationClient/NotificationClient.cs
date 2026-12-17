using _4EPlatform.Application.ClientGrpc.NotificationClient;
using Notification.Aggregator.Protos;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

public class NotificationClient : INotificationClient
{
    private readonly NotificationQueue _queue;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<NotificationClient> _logger;

    public NotificationClient(NotificationQueue queue, IHttpContextAccessor httpContextAccessor, ILogger<NotificationClient> logger)
    {
        _queue = queue;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task SendManyNotifications(NotificationsRequest notificationsRequest)
    {
        // معطّلة حالياً (الكود القديم اتشال)
        await Task.CompletedTask;
    }
    public Task<SendDynamicNotificationsResponse> SendDynamicNotifications(NotificationsDTO DTO, Guid loginUserId)
    {
        if (DTO != null)
            TryEnqueue(new[] { DTO }, isBatch: false, loginUserId);
        return Task.FromResult(new SendDynamicNotificationsResponse());
    }

    public Task<SendDynamicNotificationsListResponse> SendDynamicNotifications(List<NotificationsDTO> DTO, Guid loginUserId)
    {
        if (DTO is { Count: > 0 })
            TryEnqueue(DTO.ToList(), isBatch: true, loginUserId);
        return Task.FromResult(new SendDynamicNotificationsListResponse());
    }

    private void TryEnqueue(IReadOnlyCollection<NotificationsDTO> items, bool isBatch, Guid senderId)
    {
        try
        {
            var headers = _httpContextAccessor.HttpContext?.Request.Headers;
            _queue.Enqueue(new NotificationWorkItem(
                items, isBatch, senderId,
                headers?["Authorization"].ToString(),
                headers?["Accept-Language"].ToString()));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to enqueue notification (batch: {IsBatch})", isBatch);
        }
    }
}