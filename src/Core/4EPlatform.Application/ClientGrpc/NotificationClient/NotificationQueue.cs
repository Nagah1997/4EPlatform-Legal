using System.Threading.Channels;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.ClientGrpc.NotificationClient
{
    /// <summary>
    /// Notifications captured during the request, with the sender, token and language needed to send them later.
    /// </summary>
    public record NotificationWorkItem(
        IReadOnlyCollection<NotificationsDTO> Requests,
        bool IsBatch,
        Guid SenderId,
        string? AuthorizationToken,
        string? AcceptLanguage);

    /// <summary>
    /// In-memory queue that decouples sending notifications from the HTTP request.
    /// </summary>
    public class NotificationQueue
    {
        private readonly Channel<NotificationWorkItem> _channel =
            Channel.CreateUnbounded<NotificationWorkItem>(new UnboundedChannelOptions { SingleReader = true });

        public bool Enqueue(NotificationWorkItem item) => _channel.Writer.TryWrite(item);

        public IAsyncEnumerable<NotificationWorkItem> ReadAllAsync(CancellationToken cancellationToken)
            => _channel.Reader.ReadAllAsync(cancellationToken);
    }
}