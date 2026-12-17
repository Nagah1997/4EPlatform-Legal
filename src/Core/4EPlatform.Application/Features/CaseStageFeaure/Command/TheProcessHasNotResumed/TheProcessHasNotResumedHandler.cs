using _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.TheProcessHasNotResumed
{
    public class TheProcessHasNotResumedHandler : IRequestHandler<TheProcessHasNotResumedCommand, Result<TheProcessHasNotResumedResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> shareLocalizer;
        private readonly ILoginUserValidation loginUserValidation;
        private readonly Guid _loggedInUser;

        public TheProcessHasNotResumedHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> shareLocalizer,
            ILoginUserValidation loginUserValidation,
            IHttpContextAccessor _httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.shareLocalizer = shareLocalizer;
            this.loginUserValidation = loginUserValidation;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

        }
        /// <summary>
        /// Validates the request, verifies the logged-in user is a case team member,
        /// updates the case status to awaiting final report,
        /// clears regulatory duration dates,
        /// and resets team members progress states.
        /// </summary>
        /// <param name="request">The command containing process update data.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Returns operation result indicating success or validation errors.</returns>
        public async Task<Result<TheProcessHasNotResumedResponse>> Handle(TheProcessHasNotResumedCommand request, CancellationToken cancellationToken)
        {
            var validator = new TheProcessHasNotResumedRequestValidation(unitOfWork, shareLocalizer, loginUserValidation);
            var validationResult = await validator.ValidateAsync(request.TheProcessHasNotResumedRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<TheProcessHasNotResumedResponse>.Error(new ErrorList(errors));
            }

            var CurrentCaseStage = await unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                                                   .GetAllAsTracking(a => a.Id == request.TheProcessHasNotResumedRequest.CaseStageId && a.IsDeletion == true)
                                                   .FirstOrDefaultAsync();
            if (CurrentCaseStage == null)
                return Result.Error(new ErrorList(new List<string> { shareLocalizer["CaseStageNotFound"] }));

            var IsLogedInUserTeamMember = CurrentCaseStage.Case.CaseTeamMembers.Any(a => a.UserId == _loggedInUser);

            if (!IsLogedInUserTeamMember)
                return Result.Error(new ErrorList(new List<string> { shareLocalizer["UserNotAuthorized"] }));

            CurrentCaseStage.Case.CaseStatus = CaseStatus.AwaitingFinalReport;

            CurrentCaseStage.Case.FromRegulatoryDuration = null;
            CurrentCaseStage.Case.ToRegulatoryDuration = null;
            CurrentCaseStage.Case.RegulatoryDuration = null;
            CurrentCaseStage.Case.IsFinished = true;

            var legalSecretary = CurrentCaseStage.Case.CaseTeamMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalSecretary && x.IsActive && !x.IsRepresntor);

            if (legalSecretary == null)
                return Result.Error(new ErrorList(new List<string> { shareLocalizer["LegalSecterNotfound"] }));

            legalSecretary.CaseMemberProgress = CaseMemberProgress.InProgress;

            await unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>().UpdateAsync(CurrentCaseStage);

            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitAsync();

            return Result<TheProcessHasNotResumedResponse>.Success(
              new TheProcessHasNotResumedResponse(),
              shareLocalizer["UpdateSuccessfully"]);
        }
    }

}

