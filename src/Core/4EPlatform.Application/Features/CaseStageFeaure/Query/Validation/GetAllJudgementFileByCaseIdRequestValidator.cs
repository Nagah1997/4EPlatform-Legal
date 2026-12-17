using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByCaseId;
using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.Validation
{
    public class GetAllJudgementFileByCaseIdRequestValidator : AbstractValidator<GetAllJudgementFileByCaseIdRequest>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly Guid _loggedInUserId;

        public GetAllJudgementFileByCaseIdRequestValidator(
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

            RuleFor(x => x)
                .CustomAsync(ValidateCaseAccessAsync);
        }

        private async Task ValidateCaseAccessAsync(
            GetAllJudgementFileByCaseIdRequest request,
            ValidationContext<GetAllJudgementFileByCaseIdRequest> context,
            CancellationToken cancellationToken)
        {
            var caseStage = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                .GetAllAsTracking(x => x.State != State.Deleted && x.CaseId == request.CaseId)
                .FirstOrDefaultAsync(cancellationToken);

            if (caseStage is null)
            {
                context.AddFailure(_sharedLocalizer["NotFound"]);
                return;
            }

            var caseData = caseStage.Case;
            var caseMembers = caseData?.CaseTeamMembers
                .Where(x => x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main)
                .ToList();

            var caseMemberIds = caseMembers?.Select(x => x.UserId).ToList() ?? new List<Guid?>();

            if (!caseMemberIds.Contains(_loggedInUserId))
            {
                await _loginUserValidation.CheckLoginUserSecretLevel(null, caseData.LKSecertLevelId, caseData.Id);
            }
        }
    }
}
