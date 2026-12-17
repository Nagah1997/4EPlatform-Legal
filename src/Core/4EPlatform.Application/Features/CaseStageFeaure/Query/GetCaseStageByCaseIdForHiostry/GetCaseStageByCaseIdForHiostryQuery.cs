namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseIdForHiostry
{
    public class GetCaseStageByCaseIdForHiostryQuery : IRequest<Result<GetCaseStageByCaseIdForHiostryResponse>>
    {
        public GetCaseStageByCaseIdForHiostryRequest Request { get; set; }

        public GetCaseStageByCaseIdForHiostryQuery( GetCaseStageByCaseIdForHiostryRequest request)
        {
            Request = request;
        }

    }
}
