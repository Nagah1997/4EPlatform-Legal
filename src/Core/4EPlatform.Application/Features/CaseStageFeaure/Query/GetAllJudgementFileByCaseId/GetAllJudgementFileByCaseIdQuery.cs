namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByCaseId
{
    public class GetAllJudgementFileByCaseIdQuery : IRequest<Result<GetAllJudgementFileByCaseIdResponse>>
    {
        public GetAllJudgementFileByCaseIdRequest Request { get; set; }

        public GetAllJudgementFileByCaseIdQuery( GetAllJudgementFileByCaseIdRequest request)
        {
            Request = request;
        }

    }
}
