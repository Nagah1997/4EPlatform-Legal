using _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddClaimForPerformanceForBOG
{
    /// <summary>
    /// Handler for adding a performance claim case stage in the BOG module.
    /// </summary>
    public class AddClaimForPerformanceForBOGHandler : IRequestHandler<AddClaimForPerformanceForBOGCommand, Result<AddClaimForPerformanceForBOGResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _shareLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;

        public AddClaimForPerformanceForBOGHandler(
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

        /// <summary>
        /// Handles the addition of a performance claim case stage.
        /// </summary>
        /// <param name="request">The request containing details for the performance claim case stage.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A result containing the response with the added case stage details or errors.</returns>
        public async Task<Result<AddClaimForPerformanceForBOGResponse>> Handle(AddClaimForPerformanceForBOGCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await ValidateRequestAsync(request, cancellationToken);
            if (validationResult != null)
                return validationResult;

            var caseEntity = await GetCaseWithDetailsAsync(request.Request.CaseId, cancellationToken);
            if (caseEntity == null)
                return Result<AddClaimForPerformanceForBOGResponse>.NotFound(_shareLocalizer["CaseNotFound"]);

            if (HasExecutionCaseStage(caseEntity))
                return Result<AddClaimForPerformanceForBOGResponse>.Error(_shareLocalizer["ExecutionCaseStageAlreadyExists"]);

            var permissionResult = await EnsureUserHasPermissionAsync(caseEntity, request.Request.CaseId);
            if (permissionResult != null)
                return permissionResult;

            var pleadingStage = await GetPerformanceClaimPleadingStageAsync(cancellationToken);
            if (pleadingStage == null)
                return Result<AddClaimForPerformanceForBOGResponse>.Error(_shareLocalizer["PleadingStageNotFound"]);

            var caseTeamMember = GetLegalStudyTeamMember(caseEntity);
            if (caseTeamMember == null)
                return Result<AddClaimForPerformanceForBOGResponse>.Error(_shareLocalizer["TeamMemberNotFound"]);

            var caseStage = BuildCaseStage(request.Request.CaseId, caseEntity, pleadingStage);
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

            return Result<AddClaimForPerformanceForBOGResponse>.Success(new AddClaimForPerformanceForBOGResponse
            {
                CaseStageId = caseStage.Id
            }, _shareLocalizer["AddedSuccessfully"]);
        }

        private async Task<Result<AddClaimForPerformanceForBOGResponse>?> ValidateRequestAsync(AddClaimForPerformanceForBOGCommand request, CancellationToken cancellationToken)
        {
            var validator = new AddClaimForPerformanceForBOGValidation(_shareLocalizer);
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (validationResult.IsValid)
                return null;

            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result<AddClaimForPerformanceForBOGResponse>.Error(new ErrorList(errors));
        }

        private async Task<Case?> GetCaseWithDetailsAsync(Guid caseId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == caseId)
                .Include(x => x.CaseStages)
                .Include(x => x.CaseTeamMembers)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<Result<AddClaimForPerformanceForBOGResponse>?> EnsureUserHasPermissionAsync(Case caseEntity, Guid caseId)
        {
            var inTeamMemberValidation = _loginUserValidation
                .IsLoginUserInTeamMebmerAndMainAndActive(caseId)
                .Compile();

            var checkInTeamMember = caseEntity.CaseTeamMembers.Any(inTeamMemberValidation);
            if (checkInTeamMember)
                return null;

            await _loginUserValidation.CheckLoginUserSecretLevel(null, null, caseId);

            return Result<AddClaimForPerformanceForBOGResponse>.Error(_shareLocalizer["DontHavePermission"]);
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
            return caseEntity.CaseStages.Any(x => x.IsExecution);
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
                //CaseNumber = $"{Random.Shared.Next(0, 100000):D5}#",
                CaseStageStatus = CaseStageStatus.Inprogress,
                Index = maxIndex + 1,
                IsExecution = true,
                CaseId = caseId,
                LKPleadingStageId = pleadingStage.Id,
                LkCaseStatusId = pleadingStage.LKCaseStatusId,
                IsClaimed = true,
                CaseNumber = code
            };
        }
    }
}
