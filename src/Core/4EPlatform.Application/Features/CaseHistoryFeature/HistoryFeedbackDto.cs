namespace _4EPlatform.Application.Features.CaseHistoryFeature
{
    /// <summary>A like, a dislike or a comment left on a smart assistant history row.</summary>
    public class HistoryFeedbackDto
    {
        public string? Id { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool? IsLiked { get; set; }
        public string? Comment { get; set; }

        public static HistoryFeedbackDto From(CaseHistoryFeedback feedback) => new()
        {
            Id = feedback.Id.ToString(),
            CreatedBy = feedback.CreatedBy.ToString(),
            CreatedOn = feedback.CreatedOn,
            IsLiked = feedback.IsLiked,
            Comment = feedback.Comment
        };
    }
}
