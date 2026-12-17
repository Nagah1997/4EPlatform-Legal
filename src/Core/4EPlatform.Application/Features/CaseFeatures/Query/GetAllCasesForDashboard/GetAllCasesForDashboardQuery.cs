namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllCasesForDashboard
{
    public class GetAllCasesForDashboardQuery : IRequest<Result<GetAllCasesForDashboardResponse>>
    {
        public GetAllCasesForDashboardRequest Request { get; set; } = new();
    }
}
