using _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport;
using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatform.Domain.Models.SessionModels;
using System.Runtime.CompilerServices;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddJudgementFile
{
    /// <summary>
    /// Handles the Judgment session result.
    /// Branches by PleadingStage.pleadingType:
    ///   - Elementary / ElementaryBack / ElementaryPetition → HandleElementaryJudgment
    ///   - Appeal / AppealBack / AppealPetition             → HandleAppealJudgment
    ///   - High                                             → HandleHighJudgment
    /// Common to all branches:
    ///   - Closes the current CaseStage.
    ///   - Sets PleadingStatus / ExecutionStatus to finished.
    ///   - Applies RegulatoryDuration (ReceivingRuling).
    ///   - Switches active team member roles based on new CaseStatus.
    /// </summary>
    public class HandleJudgmentFile
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationClient _notificationClient;
        public HandleJudgmentFile(IUnitOfWork unitOfWork, INotificationClient notificationClient)
        {
            _unitOfWork = unitOfWork;
            _notificationClient = notificationClient;
        }

        public async Task<Result> HandleAsync(
            JudgmentRequest judgmentReq,
            Domain.Models.CaseModels.CaseStage caseStage,
            Case @case,
            CaseTeamMember LegalRepresntor,
            CancellationToken cancellationToken)
        {

            var pleadingStage = await _unitOfWork.Repository<PleadingStage>()
                .GetAllAsNoTracking(p => p.Id == caseStage.LKPleadingStageId)
                .FirstOrDefaultAsync(cancellationToken);

            if (pleadingStage is null)
                return Result.Error("PleadingStage not found for the current CaseStage.");

            // ── Branch by pleading type ───────────────────────────────────────────

            if (pleadingStage.pleadingData == PleadingData.Elementary || pleadingStage.pleadingData == PleadingData.Execution)
            {

                HandleElementaryJudgment(judgmentReq, @case,caseStage);
            }
            else if (pleadingStage.pleadingData == PleadingData.Appeal)
            {
                await HandleAppealJudgmentAsync(judgmentReq, @case, caseStage, cancellationToken);
            }

            else if (pleadingStage.pleadingData == PleadingData.High)
            {
                await HandleHighJudgmentAsync(judgmentReq, @case, caseStage, cancellationToken);

            }
            else
            {
                return Result.Error("Unsupported pleading type for judgment handling.");
            }

            await SwitchActiveTeamMemberAndSendManyNotifications(@case, caseStage, judgmentReq, LegalRepresntor);


            //if (caseStage.IsExecution)
            //    @case.ExecutionStatus = ExecutionStatus.finished;
            //else
            //    @case.PleadingStatus = PleadingStatus.finished;

            return Result.Success();
        }
        private static void HandleElementaryJudgment(JudgmentRequest judgmentReq, Case @case, Domain.Models.CaseModels.CaseStage caseStage)
        {
            @case.CaseStatus = judgmentReq.CaseResult switch
            {
                CaseResult.ForBOG => CaseStatus.AwaitingRivalAppeal,
                CaseResult.ForRival or CaseResult.ForBOGPartially => CaseStatus.StudyingAppealRequest,
                _ => @case.CaseStatus
            };


            if (caseStage.IsExecution)
                @case.ExecutionStatus = ExecutionStatus.verdictPronounced;
            else
                @case.PleadingStatus = PleadingStatus.verdictPronounced;

        }
        private async Task HandleAppealJudgmentAsync(
            JudgmentRequest judgmentReq,
            Case @case,
           Domain.Models.CaseModels.CaseStage caseStage,
           CancellationToken cancellationToken)
        {

            // check found caseSatge 
            var elementaryBackCaseStage = await _unitOfWork
                .Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(cs => cs.CaseId == @case.Id &&
                 cs.CaseStageStatus == CaseStageStatus.Inprogress
                                                  && cs.LKPleadingStageId != null && cs.LKPleadingStage != null
                                                  && cs.LKPleadingStage.pleadingType == pleadingType.ElementaryBack)
            .FirstOrDefaultAsync(cancellationToken);
            if (elementaryBackCaseStage is null)
            {
                @case.CaseStatus = judgmentReq.CaseResult switch
                {
                    CaseResult.ForBOG => CaseStatus.AwaitingOpponentObjection,
                    CaseResult.ForRival or CaseResult.ForBOGPartially => CaseStatus.StudyingObjectionRequest,
                    _ => @case.CaseStatus
                };

                if (caseStage.IsExecution)
                    @case.ExecutionStatus = ExecutionStatus.verdictPronounced;
                else
                    @case.PleadingStatus = PleadingStatus.verdictPronounced;
            }

            else
            {
                @case.CaseStatus = CaseStatus.UnderFollowUp;
                
                if (elementaryBackCaseStage.IsExecution)
                    @case.ExecutionStatus= ExecutionStatus.NoAction;
                else               
                    @case.PleadingStatus = PleadingStatus.NoAction;
            }
        }

        private async Task HandleHighJudgmentAsync(
            JudgmentRequest judgmentReq,
            Case @case,
           Domain.Models.CaseModels.CaseStage caseStage,
           CancellationToken cancellationToken)
        {
            var appealBackCaseStage = await _unitOfWork
                .Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(cs => cs.CaseId == @case.Id &&
                 cs.CaseStageStatus == CaseStageStatus.Inprogress
                                                  && cs.LKPleadingStageId != null && cs.LKPleadingStage != null
                                                  && cs.LKPleadingStage.pleadingType == pleadingType.AppealBack)
                            .FirstOrDefaultAsync(cancellationToken);


            if (appealBackCaseStage is null)
            {
                //@case.CaseStatus = judgmentReq.CaseResult switch
                //{
                //    CaseResult.ForBOG => CaseStatus.AwaitingFinalReport,
                //    CaseResult.ForRival or CaseResult.ForBOGPartially => CaseStatus.AwaitingFinalReport,
                //    _ => @case.CaseStatus
                //};

                @case.CaseStatus= CaseStatus.AwaitingFinalReport;
                
                if (caseStage.IsExecution)
                    @case.ExecutionStatus = ExecutionStatus.finished;
                else
                    @case.PleadingStatus = PleadingStatus.finished;
            }
            else
            {

                @case.CaseStatus = CaseStatus.UnderFollowUp;
                if (appealBackCaseStage.IsExecution)
                    @case.ExecutionStatus = ExecutionStatus.NoAction;
                else
                    @case.PleadingStatus = PleadingStatus.NoAction;
            }

        }


        private async Task SwitchActiveTeamMemberAndSendManyNotifications(Case @case,
            Domain.Models.CaseModels.CaseStage caseStage,
            JudgmentRequest judgmentReq,
            CaseTeamMember LegalRepresntor)
        {
           
            LegalRepresntor.CaseMemberProgress = CaseMemberProgress.Finished;
           
            var oppositeStageType = caseStage.IsExecution ?StageTeamMemberType.Pleading: StageTeamMemberType.Execution;

            CaseTeamMember newActiveMember = null;
            if (@case.CaseStatus == CaseStatus.AwaitingOpponentObjection || @case.CaseStatus == CaseStatus.AwaitingRivalAppeal)
            {

                LegalRepresntor.CaseMemberProgress = CaseMemberProgress.InProgress;
                newActiveMember = LegalRepresntor;

            }
            else if (@case.CaseStatus is CaseStatus.StudyingObjectionRequest
                                      or CaseStatus.StudyingAppealRequest
                                      or CaseStatus.UnderFollowUp)
            {

                LegalRepresntor.CaseMemberProgress = CaseMemberProgress.Finished;

                var legalStudy = @case.CaseTeamMembers
                    .FirstOrDefault(m => m.TeamMemberType == TeamMemberType.LegalStudy
                                      && m.IsActive
                                      && m.teamMemberChangeType == TeamMemberChangeType.Main
                                      && m.StageTeamMemberType != oppositeStageType);

                if (legalStudy is not null)
                {
                    legalStudy.CaseMemberProgress = CaseMemberProgress.InProgress;

                    newActiveMember = legalStudy;
                }
            }
           
            else if(@case.CaseStatus == CaseStatus.AwaitingFinalReport)
            {
                foreach (var item in @case.CaseTeamMembers.Where(a=>a.StageTeamMemberType != oppositeStageType))
                {
                    if(item.TeamMemberType==TeamMemberType.LegalSecretary)
                    {
                        item.CaseMemberProgress = CaseMemberProgress.InProgress;
                        newActiveMember = item;
                    }
                    else 
                    {
                        item.CaseMemberProgress = CaseMemberProgress.Finished;
                    }
                }


            }
           
            if (newActiveMember is not null)
            {
                await _notificationClient.SendManyNotifications(NotificationHelper
                    .CreateCaseNotification(CaseNotificationType.ReturnNewsPaper,
                                            new List<string> { newActiveMember.UserId.ToString() }
                                            , @case.Id, null));
            }
        }
    }
}
