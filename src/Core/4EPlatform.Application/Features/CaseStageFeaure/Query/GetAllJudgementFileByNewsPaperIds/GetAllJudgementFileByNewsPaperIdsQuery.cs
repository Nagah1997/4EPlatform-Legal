using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByCaseId;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByNewsPaperIds
{
    public class GetAllJudgementFileByNewsPaperIdsQuery : IRequest<Result<GetAllJudgementFileByCaseIdResponse>>
    {
        public GetAllJudgementFileByNewsPaperIdsRequest Request { get; set; }

        public GetAllJudgementFileByNewsPaperIdsQuery(GetAllJudgementFileByNewsPaperIdsRequest request)
        {
            Request = request;
        }
    }
}
