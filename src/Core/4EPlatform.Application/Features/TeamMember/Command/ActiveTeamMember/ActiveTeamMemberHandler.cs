using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.TeamMember.Command.ActiveTeamMember
{
    /// <summary>
    /// Handler for processing ExclusionTeamMemberCommand requests.
    /// Validates user authorization, deactivates the excluded member, activates their substitute
    /// representative, transfers permissions, and optionally adds a referral note.
    /// </summary>
    public class ActiveTeamMemberHandler : IRequestHandler<ActiveTeamMemberCommand, Result<ActiveTeamMemberResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation loginUserValidation;
        private readonly INotificationClient _notificationClient;
        private readonly ITeamMemberRefeeral teamMemberRefeeral;
        /// <summary>
        /// Initializes a new instance of the ExclusionTeamMemberHandler class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for database operations</param>
        /// <param name="sharedLocalizer">The string localizer for internationalization</param>
        /// <param name="loginUserValidation">The login user validation service</param>
        public ActiveTeamMemberHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, ILoginUserValidation loginUserValidation, INotificationClient notificationClient, ITeamMemberRefeeral teamMemberRefeeral)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            this.loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
            this.teamMemberRefeeral = teamMemberRefeeral;
        }

        /// <summary>
        /// Handles the <see cref="ActiveTeamMemberCommand"/> to activate team member assignment and transfer permissions.
        /// </summary>
        /// <param name="request">The active team member command payload.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Result containing activation status.</returns>
        public async Task<Result<ActiveTeamMemberResponse>> Handle(ActiveTeamMemberCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var repo = _unitOfWork.Repository<CaseTeamMember>();

                var IsLoginUserInTeamMebmerAndMainAndActive = repo.GetAllNoTracking()
                   .Any(loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request.CaseId));
                if (!IsLoginUserInTeamMebmerAndMainAndActive) return Result.Error("YouAreNotAuthorizedToPerformThisAction");

                // 1. Fetch the active member to be excluded 
                var excludedMember = await repo.GetAllAsTracking(x => x.Id == request.Rquset.CaseTeamMemberId && x.IsActive)
                    .FirstOrDefaultAsync(cancellationToken);

                if (excludedMember == null) return Result.Error(_sharedLocalizer["NotFoundActiveMember"]);

                // 2. Fetch the inactive substitute member (Representor) for the same CaseId and TeamMemberType
                // Assuming we must find a representative who is NOT currently active
                var substituteMember = await repo.GetAllAsTracking(x =>
                        x.CaseId == excludedMember.CaseId &&
                        //  x.IsRepresntor && 
                        x.TeamMemberType == excludedMember.TeamMemberType &&
                        x.teamMemberChangeType == TeamMemberChangeType.Main &&
                        !x.IsActive)
                    .FirstOrDefaultAsync(cancellationToken);

                if (substituteMember == null) return Result.Error(_sharedLocalizer["NotFoundSubstituteMember"]);

                // 3. Deactivate the excluded member & Activate the substitute member
                excludedMember.IsActive = false;
                substituteMember.IsActive = true;

                var oldCaseMemberProgress = excludedMember.CaseMemberProgress;

                substituteMember.CaseMemberProgress = oldCaseMemberProgress;

                if (oldCaseMemberProgress == CaseMemberProgress.InProgress)
                {
                    excludedMember.CaseMemberProgress = CaseMemberProgress.Finished;
                }

                // 4. Bulk transfer permissions back from original → substitute (single SQL UPDATE)
                await _unitOfWork.Repository<CasePermission>()
                    .ExecuteUpdateAsync(x => x.CaseTeamMemberId == excludedMember.Id,
                    s => s.SetProperty(p => p.CaseTeamMemberId, substituteMember.Id),
                    cancellationToken);

                // 5. Bulk transfer newspapers back from substitute → original (single SQL UPDATE)

                await _unitOfWork.Repository<CaseNewsPaper>()
                    .ExecuteUpdateAsync(x => x.CaseTeamMemberId == excludedMember.Id,
                       s => s.SetProperty(n => n.CaseTeamMemberId, substituteMember.Id),
                    cancellationToken);

                // 5. Optionally add CaseReferral for the substitute
                if (request.Rquset.Note != null)
                {
                    var newUserId = substituteMember.UserId.GetValueOrDefault();

                    await _unitOfWork.Repository<CaseReferral>().AddAsync(new CaseReferral
                    {
                        Id = Guid.NewGuid(),
                        CaseId = substituteMember.CaseId,
                        Note = request.Rquset.Note,
                        MemberAction = Domain.MemberAction.Referral,
                        UserId = newUserId,
                        TeamMemberType = substituteMember.TeamMemberType,
                        FreomTeammemberType = await teamMemberRefeeral.GetRoleForLogiinUser(substituteMember.CaseId)
                    });
                }
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                var receivers = new List<string>() { substituteMember.UserId.GetValueOrDefault().ToString() };
                if (receivers.Any())
                {
                    await _notificationClient.SendManyNotifications(NotificationHelper.CreateCaseNotification(CaseNotificationType.ActiveTeamMember, receivers, request.CaseId));
                }
                var result = Result<ActiveTeamMemberResponse>.Success(new ActiveTeamMemberResponse { }, _sharedLocalizer[""]);
                return result;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

        }
    }
}
