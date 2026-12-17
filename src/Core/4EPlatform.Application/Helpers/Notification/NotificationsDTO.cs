namespace _4EPlatform.Application.Helpers.Notification
{

    public partial class NotificationService
    {
        public class NotificationsDTO
        {
            public ActionType ActionType { get; set; }
            public Guid? CaseId { get; set; }
            public List<string> Receivers { get; set; } = new List<string>();
            public List<DynamicFields> DynamicFields { get; set; } = new List<DynamicFields>();

            public TeamMemberType ? TeamMemberType { get; set; }=null;

        }

    }
}