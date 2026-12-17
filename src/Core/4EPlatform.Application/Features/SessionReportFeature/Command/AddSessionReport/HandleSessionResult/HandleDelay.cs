using _4EPlatform.Domain.Models.LookUps;
using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatform.Domain.Models.SessionModels;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport.HandleSessionResult
{
    /// <summary>
    /// Handles the Delay session result:
    /// - Updates Case regulatory duration dates.
    /// - Sets PleadingStatus or ExecutionStatus to AwaitingSession.
    /// - Creates a new CaseStageSession with status InProgress.
    /// </summary>
    public class HandleDelay : IHandleSessionResult
    {
        private readonly IUnitOfWork _unitOfWork;

        public HandleDelay(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandleAsync(
            AddSessionReportRequest request,
            Domain.Models.CaseModels.CaseStage caseStage,
            Case @case,
            Domain.Models.SessionModels.CaseStageSession oldSession,
            bool IsAdd,
            Guid? sessionReportId,
            CancellationToken       cancellationToken)
        {
            var delayReq = request.delayRequest;
            //if (delayReq is null)
            //    return Result.Error("delayRequest is required when SessionResult = Delay.");

            await UpdateCaseRegulatoryDatesAsync(@case,IsAdd, delayReq, cancellationToken);
            UpdateStageAwaitingStatus(@case, caseStage);
            await CreateNextSessionAsync(caseStage, oldSession, delayReq, sessionReportId, cancellationToken);
            UpdateCaseStatus(@case);
            return Result.Success();
        }

        // ── Private helpers ───────────────────────────────────────────────────────

        private async Task UpdateCaseRegulatoryDatesAsync(
            Case         @case,
            bool         IsAdd,
            DelayRequest delayReq,
            CancellationToken cancellationToken)
        {
            var exchangeDuration = await _unitOfWork.Repository<RegulatoryDuration>()
                .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.ExchangeOfNotes
                                      && r.State == State.NotDeleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (exchangeDuration is null) return;

            @case.RegulatoryDurationId   = exchangeDuration.Id;
            @case.FromRegulatoryDuration = IsAdd ? DateTime.Now : @case.FromRegulatoryDuration;
            @case.ToRegulatoryDuration   = delayReq.DateExchangeMemo
                                           ?? DateTime.Now.AddDays((double)exchangeDuration.NumberOfDays);
        }

        private static void UpdateStageAwaitingStatus(Case @case, Domain.Models.CaseModels.CaseStage caseStage)
        {
            if (caseStage.IsExecution)
                @case.ExecutionStatus = ExecutionStatus.AwaitingSession;
            else
                @case.PleadingStatus = PleadingStatus.AwaitingSession;
        }
        private static void UpdateCaseStatus(Case @case)
        {
            @case.CaseStatus = CaseStatus.UnderFollowUp;

        }
        private async Task CreateNextSessionAsync(
          Domain.Models.CaseModels.CaseStage caseStage,
          Domain.Models.SessionModels.CaseStageSession oldSession,
            DelayRequest     delayReq,
            Guid? sessionReportId,
            CancellationToken cancellationToken)
        {

            var newSessionDate = delayReq.SessionDate ?? DateTime.Now;

            if (SessionDateConflictHelper.HasConflict(
            caseStage.CaseStageSessions,
            newSessionDate,
            excludeSessionId: oldSession.Id))
                throw new InvalidOperationException("SessionDateConflict");
            var newSession = new Domain.Models.SessionModels.CaseStageSession
            {
                CaseStageId      = caseStage.Id,
                SessionDate      = delayReq.SessionDate ?? DateTime.Now,
                SessionTime      = delayReq.SessionTime?.TimeOfDay
                                   ?? delayReq.SessionDate?.TimeOfDay
                                   ?? TimeSpan.Zero,
                DateExchangeMemo = delayReq.DateExchangeMemo,
                //Reason           = delayReq.Reason,
                sessionStatus    = SessionStatus.InProgress,
                SourceType       = oldSession.SourceType,
                OldSessionReportId = sessionReportId
            };

            await _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>().AddAsync(newSession);
        }
    }
}
