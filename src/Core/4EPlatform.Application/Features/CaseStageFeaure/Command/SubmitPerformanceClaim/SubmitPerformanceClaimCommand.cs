namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.ClaimPerformance
{
    public class ClaimPerformanceCommand : IRequest<Result<SubmitPerformanceClaimResponse>>
    {
        public SubmitPerformanceClaimRequest Request { get; set; }

        public ClaimPerformanceCommand(SubmitPerformanceClaimRequest request)
        {
            Request = request;
        }
    }
}

