namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId
{
    public class GetCaseStageByCaseIdQuery : IRequest<Result<GetCaseStageByCaseIdResponse>>
    {
        public GetCaseStageByCaseIdRequest Request { get; set; }

        public GetCaseStageByCaseIdQuery( GetCaseStageByCaseIdRequest request)
        {
            Request = request;
        }

    }
}
