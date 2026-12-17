using Notification.Aggregator.Protos;

namespace _4EPlatform.Application.IClientGrpc.NotificationClient
{
    public class NotificationsRequest
    {
        public string? Title { get; set; }
        public string? TitleEn { get; set; }
        public string? MessageAr { get; set; }
        public string? MessageEn { get; set; }
        public List<string> ReceiversIds { get; set; } = new List<string>();
        public string ActionUrl { get; set; }
        public string? ReportTitle { get; set; }
        public DateTime Date { get; set; }
        public string ? SenderId { get; set; }
    }
}
