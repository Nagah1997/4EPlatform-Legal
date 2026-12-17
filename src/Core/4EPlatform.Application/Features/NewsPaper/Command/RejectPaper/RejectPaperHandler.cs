
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using System.Linq;



namespace _4EPlatform.Application.Features.NewsPaper.Command.RejectPaper
{
    /// <summary>
    /// Handler for processing <see cref="RejectPaperCommand"/> to reject a newspaper submission.
    /// </summary>
    public class RejectPaperHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        ILoginUserValidation _loginUserValidation,
        INotificationClient _notificationClient) : IRequestHandler<RejectPaperCommand, Result<RejectPaperResponse>>
    {
        public async Task<Result<RejectPaperResponse>> Handle(RejectPaperCommand request, CancellationToken cancellationToken)
        {
            var paper = await _unitOfWork.Repository<CaseNewsPaper>()
                        .GetAllAsTracking(x => x.Id == request.NewPaperId)
                         .Include(x => x.CaseStage)
                        .ThenInclude(cs => cs.Case)
                        .ThenInclude(c => c.CaseTeamMembers)
                        .FirstOrDefaultAsync(cancellationToken);

            if (paper == null || paper.CaseStage == null || paper.CaseStage.Case == null)
                return Result<RejectPaperResponse>.Error(_sharedLocalizer["CaseStageSessionNotFound"]);
            // Check permission safely
            var checkInTeamMember = paper.CaseStage.Case.CaseTeamMembers
                .Any(_loginUserValidation
                    .IsLoginUserInTeamMebmerAndMainAndActive((Guid)paper.CaseStage.Case.Id)
                    .Compile());

            if (!checkInTeamMember)
            {
                return Result<RejectPaperResponse>.Error(_sharedLocalizer["DontHavePermission"]);
            }

            // Update paper
            paper.CaseStatus = CaseStatus.Rejected;
            paper.IsFinished = true;
            paper.IsApproved = false;

            // Update CaseStage
            paper.CaseStage.CaseStageStatus = CaseStageStatus.Finished;
            paper.CaseStage.FinishedDate = DateTime.Now;
            // Update Case
            var caseEntity = paper.CaseStage.Case;
            caseEntity.IsFinished = true;
            caseEntity.RegulatoryDurationId = null;
            caseEntity.FromRegulatoryDuration = null;
            caseEntity.ToRegulatoryDuration = null;
            caseEntity.CaseStatus = CaseStatus.AwaitingFinalReport;

            CaseTeamMember? legalSecretaryMember = caseEntity.CaseTeamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalSecretary)
                                                                             .FirstOrDefault();

            foreach (var item in caseEntity.CaseTeamMembers.Where(t => t.IsActive && t.teamMemberChangeType == TeamMemberChangeType.Main 
                                                                            && ( t.StageTeamMemberType== StageTeamMemberType.Pleading || t.StageTeamMemberType== StageTeamMemberType.All)))
            { 
                item.CaseMemberProgress = CaseMemberProgress.Finished;
            }

            if (legalSecretaryMember == null)
                return Result<RejectPaperResponse>.Error(_sharedLocalizer["legalSecretaryMemberNotFound"]);
            
            legalSecretaryMember.CaseMemberProgress = CaseMemberProgress.InProgress;
            
            if (!paper.CaseStage.IsExecution)
                caseEntity.PleadingStatus = PleadingStatus.NoAction;
            else
                caseEntity.ExecutionStatus = ExecutionStatus.NoAction;

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            await _notificationClient.SendManyNotifications(
                NotificationHelper.CreateCaseNotification(
                    CaseNotificationType.ReturnNewsPaper,
                    new List<string> { legalSecretaryMember.UserId.ToString() },
                    caseEntity.Id,
                    null));


            return Result<RejectPaperResponse>.Success(new RejectPaperResponse(), _sharedLocalizer["UpdateSuccessfully"]);
        }
    }
}
