using _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.PreparationOfPetitionNewspaper
{
    /// <summary>
    /// Handles creating a new stage/newspaper for petition preparation based on an existing case stage.
    /// </summary>
    public class PreparationOfPetitionNewspaperHandler : IRequestHandler<PreparationOfPetitionNewspaperCommand, Result<PreparationOfPetitionNewspaperResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _shareLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;

        public PreparationOfPetitionNewspaperHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> shareLocalizer,
            ILoginUserValidation loginUserValidation,
            INotificationClient notificationClient,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _shareLocalizer = shareLocalizer;
            _loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
        }

        public async Task<Result<PreparationOfPetitionNewspaperResponse>> Handle(PreparationOfPetitionNewspaperCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await ValidateRequestAsync(request, cancellationToken);
            if (validationResult != null)
                return validationResult;

            var oldCaseStage = await GetOldCaseStageAsync(request.Request.CaseStageId, cancellationToken);
            if (oldCaseStage == null)
                return Result<PreparationOfPetitionNewspaperResponse>.NotFound(_shareLocalizer["CaseStageNotFound"]);

            var permissionResult = await EnsureUserHasPermissionAsync(oldCaseStage.Case, oldCaseStage.CaseId!.Value);
            if (permissionResult != null)
                return permissionResult;

            var Pleadingstage = await _unitOfWork.Repository<PleadingStage>().GetAllAsTracking(x => x.Id == request.Request.pleadingStageId)
                                                                         .FirstOrDefaultAsync(cancellationToken);
            if (Pleadingstage == null)
                return Result<PreparationOfPetitionNewspaperResponse>.NotFound(_shareLocalizer["PleadingStageNotFound"]);


            var deadlineValidationResult = ValidateRegulatoryDuration(oldCaseStage.Case);
            if (deadlineValidationResult != null)
                return deadlineValidationResult;

            var caseTeamMember = GetLegalStudyTeamMember(oldCaseStage.Case, oldCaseStage.IsExecution);
            if (caseTeamMember == null)
                return Result<PreparationOfPetitionNewspaperResponse>.Error(_shareLocalizer["TeamMemberNotFound"]);

            var newCaseStage = BuildCaseStage(oldCaseStage, request.Request.CourtAreaId, Pleadingstage, request.Request.Code);

            Guid? caseNewsPaperId = null;
            if (request.Request.NewsPaperTemplateContent != null && request.Request.TemplateId != null)
            {
                var caseNewsPaper = BuildCaseNewsPaper(request, newCaseStage.Id, oldCaseStage.CaseId!.Value, caseTeamMember.Id);
                newCaseStage.CaseNewsPapers.Add(caseNewsPaper);
                oldCaseStage.Case.CaseStatus = CaseStatus.UnderStudy;             // // //
                caseNewsPaperId = caseNewsPaper.Id;

            }

            caseTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;
            oldCaseStage.Case.CaseStatus = CaseStatus.UnderPreparation;

            if (newCaseStage.IsExecution)
            {
                oldCaseStage.Case.ExecutionStatus = ExecutionStatus.SubmitRequest;
            }
            else
            {
                oldCaseStage.Case.PleadingStatus = PleadingStatus.SubmitRequest;
            }


            await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().AddAsync(newCaseStage);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var receivers = new List<string>();
            if (caseTeamMember.UserId.HasValue)
                receivers.Add(caseTeamMember.UserId.Value.ToString());

            if (receivers.Any())
            {
                await _notificationClient.SendManyNotifications(
                    NotificationHelper.CreateCaseNotification(
                        CaseNotificationType.PreparationOfPetitionNewspaper,
                        receivers,
                        oldCaseStage.CaseId!.Value,
                        _loggedInUser.ToString()));
            }

            return Result<PreparationOfPetitionNewspaperResponse>.Success(new PreparationOfPetitionNewspaperResponse
            {
                CaseStageId = newCaseStage.Id,
                CaseNewsPaperId = caseNewsPaperId,
            }, _shareLocalizer["AddedSuccessfully"]);
        }

        private async Task<Result<PreparationOfPetitionNewspaperResponse>?> ValidateRequestAsync(PreparationOfPetitionNewspaperCommand request, CancellationToken cancellationToken)
        {
            var validator = new PreparationOfPetitionNewspaperValidation(_shareLocalizer);
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (validationResult.IsValid)
                return null;

            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result<PreparationOfPetitionNewspaperResponse>.Error(new ErrorList(errors));
        }

        private async Task<Domain.Models.CaseModels.CaseStage?> GetOldCaseStageAsync(Guid caseStageId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsTracking(x => x.Id == caseStageId)
                .Include(x => x.Case)
                    .ThenInclude(c => c.CaseStages)
                .Include(x => x.Case)
                    .ThenInclude(c => c.CaseTeamMembers)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<Result<PreparationOfPetitionNewspaperResponse>?> EnsureUserHasPermissionAsync(Case caseEntity, Guid caseId)
        {
            var inTeamMemberValidation = _loginUserValidation
                .IsLoginUserInTeamMebmerAndMainAndActive(caseId)
                .Compile();

            var checkInTeamMember = caseEntity.CaseTeamMembers.Any(inTeamMemberValidation);
            if (checkInTeamMember)
                return null;

            await _loginUserValidation.CheckLoginUserSecretLevel(null, null, caseId);

            return Result<PreparationOfPetitionNewspaperResponse>.Error(_shareLocalizer["DontHavePermission"]);
        }

        private Result<PreparationOfPetitionNewspaperResponse>? ValidateRegulatoryDuration(Case caseEntity)
        {
            if (caseEntity.ToRegulatoryDuration.HasValue && caseEntity.ToRegulatoryDuration.Value >= DateTime.Now)
                return Result<PreparationOfPetitionNewspaperResponse>.Error(_shareLocalizer["RegulatoryDurationMustBeBeforeNow"]);

            return null;
        }

        private static CaseTeamMember? GetLegalStudyTeamMember(Case caseEntity, bool isExecution)
        {
            return caseEntity.CaseTeamMembers.FirstOrDefault(x =>
                x.TeamMemberType == TeamMemberType.LegalStudy &&
                (isExecution
                    ? x.StageTeamMemberType != StageTeamMemberType.Pleading
                    : x.StageTeamMemberType != StageTeamMemberType.Execution) &&
                x.IsActive &&
                x.teamMemberChangeType == TeamMemberChangeType.Main);
        }

        private static Domain.Models.CaseModels.CaseStage BuildCaseStage(Domain.Models.CaseModels.CaseStage oldCaseStage, Guid? courtAreaId, PleadingStage Newstage, string? Code)
        {
            var maxIndex = oldCaseStage.Case.CaseStages
                .Where(x => x.Index.HasValue)
                .Select(x => x.Index!.Value)
                .DefaultIfEmpty(0)
                .Max();


            return new Domain.Models.CaseModels.CaseStage
            {
                Id = Guid.NewGuid(),
                CaseNumber = Code,
                CaseStageStatus = CaseStageStatus.Inprogress,
                Index = maxIndex + 1,
                IsExecution = Newstage.IsExecution,        // // // 
                ParentCaseStageId = oldCaseStage.Id,
                CaseStageType = oldCaseStage.CaseStageType,
                CaseId = oldCaseStage.CaseId,
                LKPleadingStageId = Newstage.Id,
                LkCaseStatusId = Newstage.LKCaseStatusId,   // // // 
                IsClaimed = true,
                CourtAreaId = courtAreaId,

            };
        }

        private static CaseNewsPaper BuildCaseNewsPaper(
            PreparationOfPetitionNewspaperCommand request,
            Guid caseStageId,
            Guid caseId,
            Guid caseTeamMemberId)
        {
            return new CaseNewsPaper
            {
                TemplateId = request.Request.TemplateId,
                Description = request.Request.NewsPaperTemplateContent,
                CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                CaseStatus = CaseStatus.UnderStudy,             // // // 
                SourceType = SourceType.BOG,
                CaseStageId = caseStageId,
                CaseId = caseId,
                CaseTeamMemberId = caseTeamMemberId,
            };
        }
    }
}
