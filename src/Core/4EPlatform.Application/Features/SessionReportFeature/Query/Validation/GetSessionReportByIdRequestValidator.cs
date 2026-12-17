using _4EPlatform.Application.Features.SessionReportFeature.Query.GetSessionReportById;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.SessionModels;

namespace _4EPlatform.Application.Features.SessionReportFeature.Query.Validation
{
    public class GetSessionReportByIdRequestValidator : AbstractValidator<GetSessionReportByIdRequest>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly Guid _loggedInUserId;

        public GetSessionReportByIdRequestValidator(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            ILoginUserValidation loginUserValidation,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loginUserValidation = loginUserValidation;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

            RuleFor(x => x.SessionReportId)
                .NotEmpty()
                .WithMessage(_sharedLocalizer["SessionReportIdRequired"]);

            RuleFor(x => x)
                .CustomAsync(ValidateSessionReportAccessAsync);
        }

        private async Task ValidateSessionReportAccessAsync(
            GetSessionReportByIdRequest request,
            ValidationContext<GetSessionReportByIdRequest> context,
            CancellationToken cancellationToken)
        {
            var sessionReport = await _unitOfWork.Repository<SessionReport>()
                .GetAllAsTracking(x => x.State != State.Deleted && x.Id == request.SessionReportId)
                .FirstOrDefaultAsync(cancellationToken);

            if (sessionReport is null)
            {
                context.AddFailure(_sharedLocalizer["NotFound"]);
                return;
            }

            var caseData = sessionReport.CaseStageSession.CaseStage.Case;

            var caseMemberIds = caseData?.CaseTeamMembers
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
