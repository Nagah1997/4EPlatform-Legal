namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseDetailsForTeamProcessing
{
    public class GetCaseDetailsForTeamProcessingQuery : IRequest<Result<GetCaseDetailsForTeamProcessingResponse>>
    {
        public GetCaseDetailsForTeamProcessingRequest Request { get; set; }
        public GetCaseDetailsForTeamProcessingQuery(GetCaseDetailsForTeamProcessingRequest request)
        {
            this.Request = request;
        }
    }
}
