
namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByNewsPaperIds
{
    public class GetAllJudgementFileByNewsPaperIdsRequest 
    {
        public Guid CaseId { get; set; }
        public List<Guid> NewsPaperIds { get; set; } = new();
    }
}
