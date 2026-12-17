namespace _4EPlatform.Application.Features.NewsPaper.Query.GetRivalNewsPapers
{
    public class GetRivalNewsPapersRequest
    {
        public Guid CaseStageId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool Bog { get; set; }
    }
}
