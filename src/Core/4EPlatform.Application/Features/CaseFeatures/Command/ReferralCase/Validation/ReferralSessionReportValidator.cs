

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ReferralCase.Validation
{
    public class ReferralSessionReportValidator : AbstractValidator<ReferralCaseCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _resourceLocalizer;
        private readonly Guid _loggedInUser;

        public ReferralSessionReportValidator(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> resourceLocalizer,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _resourceLocalizer = resourceLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

            RuleFor(x => x.Request.CaseId)
                .NotEmpty()
                .WithMessage(_resourceLocalizer["CaseIdRequired"]);

            RuleFor(x => x)
                .CustomAsync(ValidateAccessAsync);
        }

        private async Task ValidateAccessAsync(
            ReferralCaseCommand request,
            ValidationContext<ReferralCaseCommand> context,
            CancellationToken cancellationToken)
        {
            var caseCheck = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == request.Request.CaseId && x.State != State.Deleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (caseCheck == null)
            {
                context.AddFailure(_resourceLocalizer["CaseNotFound"]);
                return;
            }
            var isUserValid = caseCheck.CaseTeamMembers.Any(m => m.UserId == _loggedInUser);
            if (!isUserValid)
            {
                context.AddFailure(_resourceLocalizer["NotAuthorized"]);
                return;
            }

            var teamMember = caseCheck.CaseTeamMembers.FirstOrDefault(m => m.UserId == _loggedInUser);
            //if ((caseCheck.CaseStatus != CaseStatus.AwaitingFinalReport)  && teamMember.TeamMemberType == TeamMemberType.LegalSecretary)
            //{
            //    context.AddFailure(_resourceLocalizer["CaseIsNotInAwaitingFinalReport"]);
            //    return;
            //}
            if (teamMember.TeamMemberType != TeamMemberType.LegalSecretary && teamMember.TeamMemberType != TeamMemberType.LegalSupervisor)
            {
                context.AddFailure(_resourceLocalizer["YouHaveToBeLegalSecretaryOrLegalSupervisor"]);
                return;
            }

            if (teamMember.CaseMemberProgress != CaseMemberProgress.InProgress)
            {
                context.AddFailure(_resourceLocalizer["YouHaveToBeInProgress"]);
                return;
            }

        }

    }
}
