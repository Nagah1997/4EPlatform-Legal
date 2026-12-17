namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageDetailsForTeamFormation
{
    public class GetCaseStageDetailsForTeamFormationQuery : IRequest<Result<GetCaseStageDetailsForTeamFormationResponse>>
    {
        public GetCaseStageDetailsForTeamFormationRequest Request { get; set; }

        public GetCaseStageDetailsForTeamFormationQuery(GetCaseStageDetailsForTeamFormationRequest request)
        {
            Request = request;
        }
    }
}
