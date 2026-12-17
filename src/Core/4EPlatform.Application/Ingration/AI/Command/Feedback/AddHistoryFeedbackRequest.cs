namespace _4EPlatform.Application.Ingration.AI.Command.Feedback
{
    /// <summary>
    /// Feedback on a smart assistant history row. Any of the two may be sent, or both together.
    /// </summary>
    public class AddHistoryFeedbackRequest
    {
        public Guid HistoryId { get; set; }
        public bool? IsLiked { get; set; }
        [PreventInjection]
        [ScriptEditor]
        public string? Comment { get; set; }
    }
}
