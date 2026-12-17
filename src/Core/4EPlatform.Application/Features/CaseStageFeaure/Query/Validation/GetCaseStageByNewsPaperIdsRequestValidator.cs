using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByNewsPaperIds;
using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.Validation
{
    public class GetCaseStageByNewsPaperIdsRequestValidator
        : AbstractValidator<GetCaseStageByNewsPaperIdsRequest>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly Guid _loggedInUserId;

        public GetCaseStageByNewsPaperIdsRequestValidator(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            ILoginUserValidation loginUserValidation,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loginUserValidation = loginUserValidation;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

            RuleFor(x => x.CaseId)
                .NotEmpty()
                .WithMessage(_sharedLocalizer["CaseIdRequired"]);

            RuleFor(x => x.NewsPaperIds)
                .NotEmpty()
                .WithMessage(_sharedLocalizer["NewsPaperIdsRequired"]);

            RuleFor(x => x)
                .CustomAsync(ValidateCaseStageAccessAsync);
        }

        private async Task ValidateCaseStageAccessAsync(
            GetCaseStageByNewsPaperIdsRequest request,
            ValidationContext<GetCaseStageByNewsPaperIdsRequest> context,
            CancellationToken cancellationToken)
        {
            var caseStages = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                .GetAllAsTracking(x =>
                    x.CaseId == request.CaseId &&
                    x.State != State.Deleted &&
                    (x.LkCaseStatus.LkCaseStatusType != LkCaseStatusType.Requset ||
                    (x.LkCaseStatus.LkCaseStatusType == LkCaseStatusType.Requset &&
                    !x.Case.CaseStages.Select(o => o.ParentCaseStageId).Contains(x.Id))) &&
                    (x.IsExecution == request.IsExecution || request.IsExecution == null))
                .ToListAsync(cancellationToken);

            if (caseStages == null || !caseStages.Any())
            {
                context.AddFailure(_sharedLocalizer["NotFound"]);
                return;
            }

            var caseData = caseStages.FirstOrDefault(x => x.State != State.Deleted)?.Case;

            if (caseData is null)
            {
                context.AddFailure(_sharedLocalizer["NotFound"]);
                return;
            }

            var caseMemberIds = caseData.CaseTeamMembers?
                .Where(x => x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main)
                .Select(x => x.UserId)
                .ToList() ?? new List<Guid?>();

            if (!caseMemberIds.Contains(_loggedInUserId))
            {
                if (!caseData.LKSecertLevelId.HasValue)
                {
                    context.AddFailure(_sharedLocalizer["NotAllowed"]);
                    return;
                }

                await _loginUserValidation.CheckLoginUserSecretLevel(null, caseData.LKSecertLevelId.Value, caseData.Id);
            }
        }
    }
}
