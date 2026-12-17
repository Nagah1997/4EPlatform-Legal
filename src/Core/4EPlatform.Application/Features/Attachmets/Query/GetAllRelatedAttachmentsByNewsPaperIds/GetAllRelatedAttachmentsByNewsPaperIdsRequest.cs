namespace _4EPlatform.Application.Features.Attachmets.Query.GetAllRelatedAttachmentsByNewsPaperIds
{
    public class GetAllRelatedAttachmentsByNewsPaperIdsRequest
    {
        public Guid CaseId { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public SourceType? SourceType { get; set; }
        
        [PreventInjection(allowNewLines: true)]
        public string? Search { get; set; }
        
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public List<Guid> NewsPaperIds { get; set; } = new();
    }
}
