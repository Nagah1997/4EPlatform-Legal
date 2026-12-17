using _4EPlatform.Application.Features.CaseNewsPaperFeature.Validation;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.EndOfThePeriodForExchangingMemo
{
    public class EndOfThePeriodForExchangingMemoHandler : IRequestHandler<EndOfThePeriodForExchangingMemoCommand, Result<EndOfThePeriodForExchangingMemoResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _shareLocalizer;
        private readonly Guid _loggedInUser;
        private readonly IWebHostEnvironment _hosting;

        public EndOfThePeriodForExchangingMemoHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> shareLocalizer, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment hosting)
        {
            _unitOfWork = unitOfWork;
            _shareLocalizer = shareLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _hosting = hosting;
        }
        /// <summary>
        /// Ends the period for exchanging memorandums for the specified case stage and session.
        /// Validates the request and verifies that the logged-in user is an active member of the case team.
        /// Updates team member progress, assigns the legal representative to continue the case,
        /// updates the case status and regulatory duration, and saves the changes.
        /// </summary>
        /// <param name="request">The command containing the case stage and session information.</param>
        /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
        /// <returns>
        /// A result containing the updated case and case stage identifiers,
        /// or an error result if validation or any required entity checks fail.
        /// </returns>

        public async Task<Result<EndOfThePeriodForExchangingMemoResponse>> Handle(EndOfThePeriodForExchangingMemoCommand request, CancellationToken cancellationToken)
        {
            var ValidateCase = await new EndOfThePeriodForExchangingMemoRequestValidation(_shareLocalizer).ValidateAsync(request.EndOfThePeriodForExchangingMemoRequest, cancellationToken);

            if (!ValidateCase.IsValid)
                return Result.Error(new ErrorList(ValidateCase.Errors.Select(e => e.ErrorMessage).ToList()));



            var casestage = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                                             .GetAllAsTracking(a => a.Id == request.EndOfThePeriodForExchangingMemoRequest.CaseStageId)
                                             .FirstOrDefaultAsync();
            if (casestage is null)
                return Result.Error(new ErrorList(new List<string> { _shareLocalizer["CaseStageNotFound"] }));

            var CurrentCase = casestage.Case;

            if (CurrentCase is null)
                return Result.Error(new ErrorList(new List<string> { _shareLocalizer["CaseNotFound"] }));

            var TeamMembers = CurrentCase.CaseTeamMembers.Where(a => a.IsActive == true && a.teamMemberChangeType == TeamMemberChangeType.Main).ToList();

            var IsAllowed = TeamMembers.Where(a => a.UserId == _loggedInUser && a.CaseMemberProgress == CaseMemberProgress.InProgress)
                                       .Any();
            if (IsAllowed != true)
                return Result.Error(new ErrorList(new List<string> { _shareLocalizer["UserNotAllowed"] }));


            if (casestage.IsExecution == true)
            {
                var AllExcutionTeam = TeamMembers.Where(a => a.StageTeamMemberType != StageTeamMemberType.Pleading).ToList();
                foreach (var member in AllExcutionTeam)
                {
                    member.CaseMemberProgress = CaseMemberProgress.Finished;
                }
                var Represntor = TeamMembers.Where(a => a.TeamMemberType == TeamMemberType.LegalRepresntor &&
                                                        a.StageTeamMemberType != StageTeamMemberType.Pleading)
                                            .FirstOrDefault();
                if (Represntor == null)
                    return Result.Error(new ErrorList(new List<string> { _shareLocalizer["ThereisNoExecutionRepresntor"] }));

                Represntor.CaseMemberProgress = CaseMemberProgress.InProgress;

                CurrentCase.ExecutionStatus = ExecutionStatus.AwaitingSession;
            }
            else
            {
                var AllPleadingTeam = TeamMembers.Where(a => a.StageTeamMemberType != StageTeamMemberType.Execution).ToList();
                foreach (var member in AllPleadingTeam)
                {
                    member.CaseMemberProgress = CaseMemberProgress.Finished;
                }
                var Represntor = TeamMembers.Where(a => a.TeamMemberType == TeamMemberType.LegalRepresntor &&
                                                        a.StageTeamMemberType != StageTeamMemberType.Execution)
                                            .FirstOrDefault();

                if (Represntor == null)
                    return Result.Error(new ErrorList(new List<string> { _shareLocalizer["ThereisNoPleadingRepresntor"] }));

                Represntor.CaseMemberProgress = CaseMemberProgress.InProgress;

                CurrentCase.PleadingStatus = PleadingStatus.AwaitingSession;

            }

            var Session = await _unitOfWork.Repository<_4EPlatform.Domain.Models.SessionModels.CaseStageSession>()
                                             .GetAllAsTracking(a => a.Id == request.EndOfThePeriodForExchangingMemoRequest.SessionId)
                                             .FirstOrDefaultAsync();
            if (Session is null)
                return Result.Error(new ErrorList(new List<string> { _shareLocalizer["SessionNotFound"] }));

            var regulatoryID = await _unitOfWork.Repository<RegulatoryDuration>()
                                              .GetAllAsTracking(a => a.regulatoryDurationType == RegulatoryDurationType.session)
                                              .Select(a => a.Id)
                                              .FirstOrDefaultAsync();

            CurrentCase.RegulatoryDurationId = regulatoryID;

            CurrentCase.FromRegulatoryDuration = DateTime.Now;
            CurrentCase.ToRegulatoryDuration = Session.SessionDate;

            await _unitOfWork.Repository<Case>().UpdateAsync(CurrentCase);
            await _unitOfWork.Repository<CaseTeamMember>().UpdateRangeAsync(TeamMembers);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();


            return Result<EndOfThePeriodForExchangingMemoResponse>.Success(new EndOfThePeriodForExchangingMemoResponse
            {
                CaseID = CurrentCase.Id,
                CaseStageID = casestage.Id

            }, _shareLocalizer["UpdatedSuccessfully"]);


        }
    }
}
