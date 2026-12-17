

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ExecutionCase
{
    public record ExecutionCaseRequest
    {
        public Guid CaseStageID { get; init; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; init; }
    }
}
