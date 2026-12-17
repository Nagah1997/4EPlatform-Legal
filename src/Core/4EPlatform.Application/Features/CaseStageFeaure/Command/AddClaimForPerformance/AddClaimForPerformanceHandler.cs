using _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddClaimForPerformance
{
    /// <summary>
    /// Handles adding a performance-claim stage for a case by validating the request,
    /// checking user access, creating a new execution case stage, and creating the
    /// related case newspaper entry in a single transaction.
    /// </summary>
    public class AddClaimForPerformanceHandler : IRequestHandler<AddClaimForPerformanceCommand, Result<AddClaimForPerformanceResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _shareLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;
        private readonly IWebHostEnvironment _hosting;

        public AddClaimForPerformanceHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> shareLocalizer,
            ILoginUserValidation loginUserValidation,
            INotificationClient notificationClient,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment hosting)
        {
            _unitOfWork = unitOfWork;
            _shareLocalizer = shareLocalizer;
            _loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _hosting = hosting;
        }

        /// <summary>
        /// Executes the AddClaimForPerformance workflow and returns the created case stage
        /// and newspaper identifiers when successful.
        /// </summary>
        public async Task<Result<AddClaimForPerformanceResponse>> Handle(AddClaimForPerformanceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await ValidateRequestAsync(request, cancellationToken);
            if (validationResult != null)
                return validationResult;

            var caseEntity = await GetCaseWithDetailsAsync(request.Request.CaseId, cancellationToken);
            if (caseEntity == null)
                return Result<AddClaimForPerformanceResponse>.NotFound(_shareLocalizer["CaseNotFound"]);

            if (HasExecutionCaseStage(caseEntity))
                return Result<AddClaimForPerformanceResponse>.Error(_shareLocalizer["ExecutionCaseStageAlreadyExists"]);

            var permissionResult = await EnsureUserHasPermissionAsync(caseEntity, request.Request.CaseId);
            if (permissionResult != null)
                return permissionResult;

            var pleadingStage = await GetPerformanceClaimPleadingStageAsync(cancellationToken);
            if (pleadingStage == null)
                return Result<AddClaimForPerformanceResponse>.Error(_shareLocalizer["PleadingStageNotFound"]);

            var caseTeamMember = GetLegalStudyTeamMember(caseEntity);
            if (caseTeamMember == null)
                return Result<AddClaimForPerformanceResponse>.Error(_shareLocalizer["TeamMemberNotFound"]);

            var caseStage = BuildCaseStage(request.Request.CaseId, caseEntity, pleadingStage);
            var caseNewsPaper = await BuildCaseNewsPaper(request, caseStage.Id, caseTeamMember.Id, _hosting);
            caseStage.CaseNewsPapers.Add(caseNewsPaper);



            await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().AddAsync(caseStage);

            caseTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var receivers = new List<string>();
            if (caseTeamMember.UserId.HasValue)
                receivers.Add(caseTeamMember.UserId.Value.ToString());

            if (receivers.Any())
            {
                await _notificationClient.SendManyNotifications(
                    NotificationHelper.CreateCaseNotification(
                        CaseNotificationType.AddClaimForPerformance,
                        receivers,
                        caseEntity.Id,
                        _loggedInUser.ToString()));
            }

            return Result<AddClaimForPerformanceResponse>.Success(new AddClaimForPerformanceResponse
            {
                CaseStageId = caseStage.Id,
                CaseNewsPaperId = caseNewsPaper.Id,
            }, _shareLocalizer["AddedSuccessfully"]);
        }

        private async Task<Result<AddClaimForPerformanceResponse>?> ValidateRequestAsync(AddClaimForPerformanceCommand request, CancellationToken cancellationToken)
        {
            var validator = new AddClaimForPerformanceValidation(_shareLocalizer);
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (validationResult.IsValid)
                return null;

            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result<AddClaimForPerformanceResponse>.Error(new ErrorList(errors));
        }

        private async Task<Case?> GetCaseWithDetailsAsync(Guid caseId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == caseId)
                .Include(x => x.CaseStages)
                .Include(x => x.CaseTeamMembers)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<Result<AddClaimForPerformanceResponse>?> EnsureUserHasPermissionAsync(Case caseEntity, Guid caseId)
        {
            var inTeamMemberValidation = _loginUserValidation
                .IsLoginUserInTeamMebmerAndMainAndActive(caseId)
                .Compile();

            var checkInTeamMember = caseEntity.CaseTeamMembers.Any(inTeamMemberValidation);
            if (checkInTeamMember)
                return null;

            await _loginUserValidation.CheckLoginUserSecretLevel(null, null, caseId);

            return Result<AddClaimForPerformanceResponse>.Error(_shareLocalizer["DontHavePermission"]);
        }

        private async Task<PleadingStage?> GetPerformanceClaimPleadingStageAsync(CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<PleadingStage>()
                .GetAllAsNoTracking(x => x.pleadingType == pleadingType.SubmittingAPerformanceClaim)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private static CaseTeamMember? GetLegalStudyTeamMember(Case caseEntity)
        {
            return caseEntity.CaseTeamMembers.FirstOrDefault(x =>
                x.TeamMemberType == TeamMemberType.LegalStudy &&
                x.StageTeamMemberType != StageTeamMemberType.Pleading &&
                x.IsActive &&
                x.teamMemberChangeType == TeamMemberChangeType.Main);
        }

        private static bool HasExecutionCaseStage(Case caseEntity)
        {
            return caseEntity.CaseStages.Any(x => x.IsExecution && x.CaseStageStatus == CaseStageStatus.Inprogress);
        }

        private static Domain.Models.CaseModels.CaseStage BuildCaseStage(Guid caseId, Case caseEntity, PleadingStage pleadingStage)
        {
            var maxIndex = caseEntity.CaseStages
                .Where(x => x.Index.HasValue)
                .Select(x => x.Index!.Value)
                .DefaultIfEmpty(0)
                .Max();
            var code = CodeGeneratorHelper.GenerateCode();
            return new Domain.Models.CaseModels.CaseStage
            {
                Id = Guid.NewGuid(),
                CaseStageStatus = CaseStageStatus.Inprogress,
                Index = maxIndex + 1,
                IsExecution = true,
                CaseId = caseId,
                LKPleadingStageId = pleadingStage.Id,
                LkCaseStatusId = pleadingStage.LKCaseStatusId,
                IsClaimed = false,
                CaseNumber = code
            };
        }

        private static async Task<CaseNewsPaper> BuildCaseNewsPaper(AddClaimForPerformanceCommand request, Guid caseStageId, Guid caseTeamMemberId, IWebHostEnvironment _hosting)
        {
            var newspaper = new CaseNewsPaper
            {
                TemplateId = request.Request.TemplateId,
                Description = request.Request.NewsPaperTemplateContent,
                CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                CaseStatus = CaseStatus.UnderPreparation,
                SourceType = SourceType.BOG,
                CaseStageId = caseStageId,
                CaseId = request.Request.CaseId,
                CaseTeamMemberId = caseTeamMemberId,
            };
            if (request.Request.TemplateId != null)
                await AddCaseNewsPaperDepartmentHelper.Add(newspaper, request.Request.CaseNewsPaperDepartments, _hosting);
            return newspaper;
        }
    }
}
