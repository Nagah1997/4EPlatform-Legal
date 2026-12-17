using _4EPlatform.Application.Features.SessionReportFeature.Query.GetAllAttachementBySessionReportId;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.SessionModels;

namespace _4EPlatform.Application.Features.SessionReportFeature.Query.Validation
{
    public class GetAllAttachementBySessionReportIdRequestValidator
            : AbstractValidator<GetAllAttachementBySessionReportIdRequest>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly Guid _loggedInUserId;

        public GetAllAttachementBySessionReportIdRequestValidator(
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
            GetAllAttachementBySessionReportIdRequest request,
            ValidationContext<GetAllAttachementBySessionReportIdRequest> context,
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
                await _loginUserValidation.CheckLoginUserSecretLevel(null, caseData.LKSecertLevelId, caseData.Id);
            }
        }
    }
}
