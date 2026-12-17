using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.CaseStageSession.Command.AddSessionForDeletedStage
{
    public class AddSessionForDeletedStageHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer , IWebHostEnvironment _webHost) : IRequestHandler<AddSessionForDeletedStageCommand, Result<AddSessionForDeletedStageResponse>>
    {
        /// <summary>
        /// Reopens a deleted case stage by validating deletion state, resetting case completion,
        /// updating stage court/session metadata, and creating a new in-progress session.
        /// </summary>
        public async Task<Result<AddSessionForDeletedStageResponse>> Handle(AddSessionForDeletedStageCommand request, CancellationToken cancellationToken)
        {
            var validator = new AddSessionForDeletedStageValidator(_sharedLocalizer);
            var validationResult = validator.Validate(request.Request);
            if (!validationResult.IsValid)
                return Result<AddSessionForDeletedStageResponse>.Error(new ErrorList(validationResult.Errors.Select(x => x.ErrorMessage).ToList()));

            var caseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsTracking(x => x.Id == request.Request.CaseStageId)
                .Include(x => x.Case)
                    .ThenInclude(x => x.CaseTeamMembers)
                .FirstOrDefaultAsync(cancellationToken);

            if (caseStage == null)
                return Result<AddSessionForDeletedStageResponse>.Error(_sharedLocalizer["CaseStageNotFound"]);

            if (SessionDateConflictHelper.HasConflict(caseStage.CaseStageSessions, request.Request.SessionDate))
                return Result<AddSessionForDeletedStageResponse>.Error(_sharedLocalizer["SessionDateConflict"]);

            var caseEntity = caseStage.Case;

            if (caseEntity == null)
                return Result<AddSessionForDeletedStageResponse>.Error(_sharedLocalizer["CaseNotFound"]);

            if (caseEntity.CaseStatus != CaseStatus.UnderFollowUp)
            {
                return Result<AddSessionForDeletedStageResponse>.Error(_sharedLocalizer["MustCaseIsUnderFollowUp"]);
            }

            if (caseStage.IsDeletion)
            {
                caseEntity.IsFinished = false;
                caseStage.CaseStageStatus = CaseStageStatus.Inprogress;
                caseStage.IsDeletion = false;
            }

            caseStage.CourtAreaId = request.Request.CourtAreaId;
            caseStage.JudgeName = request.Request.JudgementName;

            //check if ther is session in same stage with same date and time
            var existingSession = await _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>()
                    .GetAllAsNoTracking(s => s.CaseStageId == caseStage.Id
                                        && s.SessionDate == request.Request.SessionDate
                                        && s.SessionTime == request.Request.SessionTime
                                        && s.State != State.Deleted)
                    .FirstOrDefaultAsync(cancellationToken);
            if (existingSession != null)
            {
                return Result<AddSessionForDeletedStageResponse>.Error(_sharedLocalizer["SessionWithSameDateTimeExists"]);
            }
            var caseStageSession = new Domain.Models.SessionModels.CaseStageSession
            {
                CaseStageId = caseStage.Id,
                SessionDate = request.Request.SessionDate,
                SessionTime = request.Request.SessionTime,
                DateExchangeMemo = request.Request.DateExchangeMemo,
                JudgementName = request.Request.JudgementName,
                sessionStatus = SessionStatus.InProgress,
                SourceType = SourceType.BOG
            };
            await _unitOfWork.Repository<_4EPlatform.Domain.Models.SessionModels.CaseStageSession>().AddAsync(caseStageSession);
            await _unitOfWork.SaveChangesAsync();
            var targetStageTeamMemberType = caseStage.IsExecution
            ? StageTeamMemberType.Execution
            : StageTeamMemberType.Pleading;
            if (request.Request.Attachment != null)
            {
                var path = await Upload.UploadFileSmartAsync(request.Request.Attachment, _webHost, "CaseStageSession");            
               
                var caseNewsPasr= new CaseNewsPaper{
                    CaseStageId = caseStage.Id,
                    FilePath = path,
                    Name = Upload.GetFileName(request.Request.Attachment.FileName),
                    CaseStatus = caseStage.IsClaimed ? CaseStatus.Accepted : CaseStatus.UnderStudy,
                    CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                    SourceType = caseStage.IsClaimed ? SourceType.BOG : SourceType.Rival,
                    CaseId= caseStage.CaseId,
                    IsApproved = caseStage.IsClaimed ? true : false,
                    IsFinished = true,
                    ApprovalDate = DateTime.Now ,
                    CaseStageSessionId = caseStageSession.Id,
                    CaseTeamMemberId= caseStage.IsClaimed ? null : caseEntity.CaseTeamMembers 
                    .FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalStudy 
                                     && x.IsActive && x.State != State.Deleted && x.teamMemberChangeType == TeamMemberChangeType.Main
                                     && (x.StageTeamMemberType == StageTeamMemberType.All|| x.StageTeamMemberType == targetStageTeamMemberType))?.Id
                };

               await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(caseNewsPasr);
            }

            var regulatoryDuration = await _unitOfWork.Repository<RegulatoryDuration>()
                .GetAllAsNoTracking(x => x.regulatoryDurationType == RegulatoryDurationType.ExchangeOfNotes)
                .FirstOrDefaultAsync(cancellationToken);

            caseEntity.RegulatoryDurationId = regulatoryDuration?.Id;
            caseEntity.FromRegulatoryDuration = DateTime.Now;
            caseEntity.ToRegulatoryDuration = request.Request.DateExchangeMemo;

            if (caseStageSession.CaseStage.IsExecution)
            {
                caseEntity.ExecutionStatus = ExecutionStatus.AwaitingSession;
            }
            else
            {
                caseEntity.PleadingStatus = PleadingStatus.AwaitingSession;
            }

        

            var teamMembersToActivate = caseEntity.CaseTeamMembers
                .Where(x => x.IsActive
                         && x.State != State.Deleted
                         && x.teamMemberChangeType == TeamMemberChangeType.Main
                         && (x.StageTeamMemberType == StageTeamMemberType.All
                          || x.StageTeamMemberType == targetStageTeamMemberType)
                         && (x.TeamMemberType == TeamMemberType.LegalStudy
                          || x.TeamMemberType == TeamMemberType.LegalRepresntor));

            foreach (var teamMember in teamMembersToActivate)
            {
                teamMember.CaseMemberProgress = CaseMemberProgress.InProgress;
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<AddSessionForDeletedStageResponse>.Success(
                new AddSessionForDeletedStageResponse { SessionId = caseStageSession.Id },
                _sharedLocalizer["AddedSuccessfully"]);
        }
    }
}
