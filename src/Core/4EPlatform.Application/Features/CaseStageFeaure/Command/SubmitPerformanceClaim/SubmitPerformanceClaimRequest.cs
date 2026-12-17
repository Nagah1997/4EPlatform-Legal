namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.ClaimPerformance
{
    public class SubmitPerformanceClaimRequest
    {
        public Guid CaseStageId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Code { get; set; } = string.Empty;
    }
}

