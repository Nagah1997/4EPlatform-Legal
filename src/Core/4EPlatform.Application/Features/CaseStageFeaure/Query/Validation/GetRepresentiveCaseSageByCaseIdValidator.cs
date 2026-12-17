using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetRepresentiveCaseSageByCaseId;
using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.Validation
{
    public class GetRepresentiveCaseSageByCaseIdValidator : AbstractValidator<GetRepresentiveCaseSageByParentCaseStageIdRequest>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly Guid _loggedInUserId;

        public GetRepresentiveCaseSageByCaseIdValidator(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            ILoginUserValidation loginUserValidation,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loginUserValidation = loginUserValidation;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

            RuleFor(x => x.ParentCaseStageId)
                .NotEmpty()
                .WithMessage(_sharedLocalizer["ParentCaseStageIdRequired"]);

            RuleFor(x => x)
                .CustomAsync(ValidateCaseStageAccessAsync);
        }

        private async Task ValidateCaseStageAccessAsync(
            GetRepresentiveCaseSageByParentCaseStageIdRequest request,
            ValidationContext<GetRepresentiveCaseSageByParentCaseStageIdRequest> context,
            CancellationToken cancellationToken)
        {
            var caseStages = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                    .GetAllAsTracking(x => x.State != State.Deleted &&
                                           x.Id == request.ParentCaseStageId).FirstOrDefaultAsync(cancellationToken);

            if (caseStages == null )
            {
                context.AddFailure(_sharedLocalizer["NotFound"]);
                return;
            }

            var caseData = caseStages?.Case;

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
