namespace _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport.HandleSessionResult
{
    public interface IHandleSessionResult
    {
        Task<Result> HandleAsync(
            AddSessionReportRequest request,
            Domain.Models.CaseModels.CaseStage caseStage,
            Case                     @case,
            Domain.Models.SessionModels.CaseStageSession oldSession,
            bool                     IsAdd,
            Guid ? sessionReportId,
            CancellationToken        cancellationToken);
    }
}
