namespace _4EPlatform.Application.Ingration.AI.Command.Feedback
{
    public class AddHistoryFeedbackResponse
    {
        public Guid HistoryId { get; set; }
        public Guid? LikeId { get; set; }
        public Guid? CommentId { get; set; }
    }
}
