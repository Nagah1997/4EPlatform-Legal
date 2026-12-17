using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByNewsPaperIds;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Validation
{
    public class GetFinalReportsByNewsPaperIdsRequestValidator : AbstractValidator<GetFinalReportsByNewsPaperIdsRequest>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _resourceLocalizer;
        private readonly IValidateUserLevelSecret _validateUserLevelSecret;
        private readonly Guid _loggedInUser;

        public GetFinalReportsByNewsPaperIdsRequestValidator(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> resourceLocalizer,
            IValidateUserLevelSecret validateUserLevelSecret,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _resourceLocalizer = resourceLocalizer;
            _validateUserLevelSecret = validateUserLevelSecret;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

            RuleFor(x => x.CaseId)
                .NotEmpty()
                .WithMessage(_resourceLocalizer["CaseIdRequired"]);

            RuleFor(x => x)
                .CustomAsync(ValidateAccessAsync);
        }

        private async Task ValidateAccessAsync(
            GetFinalReportsByNewsPaperIdsRequest request,
            ValidationContext<GetFinalReportsByNewsPaperIdsRequest> context,
            CancellationToken cancellationToken)
        {
            var isUserValid = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(x => x.CaseId == request.CaseId && x.CaseNewsPaperType == CaseNewsPaperType.FinalReport)
                .AnyAsync(x => x.Case.CaseTeamMembers.Any(m => m.UserId == _loggedInUser), cancellationToken);

            if (isUserValid)
                return;

            var caseId = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(x => x.CaseId == request.CaseId && x.CaseNewsPaperType == CaseNewsPaperType.FinalReport)
                .Select(x => x.CaseId)
                .FirstOrDefaultAsync(cancellationToken);

            if (caseId == Guid.Empty)
            {
                context.AddFailure(_resourceLocalizer["NewsPaperNotFound"]);
                return;
            }

            if (caseId.HasValue)
            {
                await _validateUserLevelSecret.CheckSecretLevel(caseId.Value);
            }
        }
    }
}
