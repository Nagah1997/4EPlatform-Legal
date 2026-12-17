using _4EPlatform.Domain.Models.LookUps;
using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatform.Domain.Models.SessionModels;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport.HandleSessionResult
{
    /// <summary>
    /// Handles the Deletion (Cancellation) session result:
    /// - Sets a resumption deadline on the Case (date comes from Frontend).
    /// - Updates CaseStatus based on IsClaimed.
    /// - Updates PleadingStatus / ExecutionStatus to finished.
    /// - Switches active team member roles.
    /// NOTE: Does NOT close CaseStage or create a new one.
    /// </summary>
    public class HandleDeletion : IHandleSessionResult
    {
        private readonly IUnitOfWork _unitOfWork;

        public HandleDeletion(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandleAsync(
            AddSessionReportRequest request,
             Domain.Models.CaseModels.CaseStage caseStage,
             Case                    @case,
             Domain.Models.SessionModels.CaseStageSession oldSession,
             bool IsAdd,
             Guid? sessionReportId,
            CancellationToken       cancellationToken)
        {
            var deletionReq = request.deletionRequest;
            //if (deletionReq is null)
            //    return Result.Error("deletionRequest is required when SessionResult = Deletion.");

            await UpdateCaseRegulatoryDatesAsync(@case,IsAdd, deletionReq, cancellationToken);
            UpdateCaseStatus(@case, caseStage);
            UpdateStageFinishedStatus(@case, caseStage);
           
            caseStage.IsDeletion = true;
            caseStage.CaseStageStatus= CaseStageStatus.Finished;
            SwitchActiveTeamMember(@case, caseStage);

            return Result.Success();
        }

        // ── Private helpers ───────────────────────────────────────────────────────

        private async Task UpdateCaseRegulatoryDatesAsync(
            Case            @case,
            bool            IsAdd,
            DeletionRequest deletionReq,
            CancellationToken cancellationToken)
        {
            // ToRegulatoryDuration comes directly from the Frontend so the user
            // can skip official holidays — we only use the DB value as a fallback.
            var resumptionDuration = await _unitOfWork.Repository<RegulatoryDuration>()
                .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.ResumptionOfTheRoute
                                      && r.State == State.NotDeleted)
                .FirstOrDefaultAsync(cancellationToken);

            @case.RegulatoryDurationId   = resumptionDuration?.Id;
            @case.FromRegulatoryDuration =IsAdd ? DateTime.Now : @case.FromRegulatoryDuration;
            @case.ToRegulatoryDuration   = deletionReq.ReturnCaseDuration
                                           ?? (resumptionDuration is not null
                                               ? DateTime.Now.AddDays((double)resumptionDuration.NumberOfDays)
                                               : null);
        }

        private static void UpdateCaseStatus(Case @case, Domain.Models.CaseModels.CaseStage caseStage)
        {
            @case.CaseStatus = caseStage.IsClaimed
                ? CaseStatus.ProposingResumptionRequest 
                : CaseStatus.AwaitingResumptionDeadline;
        }

        private static void UpdateStageFinishedStatus(Case @case, Domain.Models.CaseModels.CaseStage caseStage)
        {
            if (caseStage.IsExecution)
                @case.ExecutionStatus = ExecutionStatus.finished;
            else
                @case.PleadingStatus = PleadingStatus.finished;
        }

        /// <summary>
        /// Finishes the currently active member and activates the next one
        /// based on IsClaimed: Representative (claimed) or LegalStudy (not claimed).
        /// </summary>
        private static void SwitchActiveTeamMember(Case @case, Domain.Models.CaseModels.CaseStage caseStage)
        {
            // Members of the opposite stage type are excluded (Execution ↔ Pleading)
            var oppositeStageType = caseStage.IsExecution
                ? StageTeamMemberType.Pleading
                : StageTeamMemberType.Execution;

            var activeMember = @case.CaseTeamMembers
                .FirstOrDefault(m => m.IsActive
                                  && m.teamMemberChangeType == TeamMemberChangeType.Main
                                  && m.StageTeamMemberType != oppositeStageType
                                  && m.CaseMemberProgress == CaseMemberProgress.InProgress);

            //if (activeMember is not null)
            //    activeMember.CaseMemberProgress = CaseMemberProgress.Finished;
            //var oppositeStageType = caseStage.IsExecution
            //    ? StageTeamMemberType.Pleading
            //    : StageTeamMemberType.Execution;

            //var activeMember = @case.CaseTeamMembers
            //    .FirstOrDefault(m => m.IsActive
            //                      && m.teamMemberChangeType == TeamMemberChangeType.Main
            //                      && m.StageTeamMemberType != oppositeStageType
            //                      && m.CaseMemberProgress == CaseMemberProgress.InProgress);

            //if (activeMember is not null)
            //    activeMember.CaseMemberProgress = CaseMemberProgress.Finished;

            var nextMemberType = caseStage.IsClaimed
                ? TeamMemberType.LegalStudy
                : TeamMemberType.LegalRepresntor;

            var nextMember = @case.CaseTeamMembers
                .FirstOrDefault(m => m.TeamMemberType == nextMemberType
                                  && m.IsActive
                                  && m.teamMemberChangeType == TeamMemberChangeType.Main
                                  && m.StageTeamMemberType != oppositeStageType);

            if (nextMember is not null)
                nextMember.CaseMemberProgress = CaseMemberProgress.InProgress;
        }
    }
}
