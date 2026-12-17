namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetRepresentiveCaseSageByCaseId
{
    public class GetRepresentiveCaseSageByParentCaseStageIdQuery : IRequest<Result<GetRepresentiveCaseSageByParentCaseStageIdResponse>>
    {
        public GetRepresentiveCaseSageByParentCaseStageIdRequest Request { get; set; }

        public GetRepresentiveCaseSageByParentCaseStageIdQuery( GetRepresentiveCaseSageByParentCaseStageIdRequest request)
        {
            Request = request;
        }

    }
}
