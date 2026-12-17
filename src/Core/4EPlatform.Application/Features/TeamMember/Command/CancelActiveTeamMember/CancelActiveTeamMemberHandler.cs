using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.TeamMember.Command.CancelActiveTeamMember
{

    namespace _4EPlatform.Application.Features.TeamMember.Command.CancelActiveTeamMember
    {
        /// <summary>
        /// Handler for processing CancelActiveTeamMemberCommand requests.
        /// Reverses a previous activation: deactivates the substitute representative,
        /// re-activates the original member, transfers back permissions and newspapers,
        /// and optionally adds a referral note.
        /// </summary>
        public class CancelActiveTeamMemberHandler : IRequestHandler<CancelActiveTeamMemberCommand, Result<CancelActiveTeamMemberResponse>>
        {
            private readonly IUnitOfWork _unitOfWork;
            private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
            private readonly ILoginUserValidation loginUserValidation;
            private readonly INotificationClient _notificationClient;
            private readonly ITeamMemberRefeeral teamMemberRefeeral;
            /// <summary>
            /// Initializes a new instance of the CancelActiveTeamMemberHandler class.
            /// </summary>
            /// <param name="unitOfWork">The unit of work for database operations</param>
            /// <param name="sharedLocalizer">The string localizer for internationalization</param>
            /// <param name="loginUserValidation">The login user validation service</param>
            public CancelActiveTeamMemberHandler(
                IUnitOfWork unitOfWork,
                IStringLocalizer<SharedResource> sharedLocalizer,
                ILoginUserValidation loginUserValidation,
                INotificationClient notificationClient,
                ITeamMemberRefeeral teamMemberRefeeral)
            {
                _unitOfWork = unitOfWork;
                _sharedLocalizer = sharedLocalizer;
                this.loginUserValidation = loginUserValidation;
                _notificationClient = notificationClient;
                this.teamMemberRefeeral = teamMemberRefeeral;
            }

            public async Task<Result<CancelActiveTeamMemberResponse>> Handle(CancelActiveTeamMemberCommand request, CancellationToken cancellationToken)
            {
                await _unitOfWork.BeginTransactionAsync();

                try
                {
                    var repo = _unitOfWork.Repository<CaseTeamMember>();

                    // Authorization: ensure the logged-in user is a main active member on this case
                    var isAuthorized = repo.GetAllNoTracking()
                        .Any(loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request.CaseId));
                    if (!isAuthorized)
                        return Result.Error("YouAreNotAuthorizedToPerformThisAction");

                    // 1. Fetch the currently active substitute member to be deactivated
                    //    (IsRepresntor = true, IsActive = true) � this is the one whose activation we are cancelling
                    var substituteMember = await repo.GetAllAsTracking(x =>
                            x.Id == request.Request.CaseTeamMemberId &&
                            //    x.IsRepresntor &&
                            x.IsActive)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (substituteMember == null)
                        return Result.Error(_sharedLocalizer["NotFoundActiveSubstituteMember"]);

                    // 2. Find the original member to restore:
                    //    same CaseId and TeamMemberType, NOT a representor, currently inactive
                    var originalMember = await repo.GetAllAsTracking(x =>
                            x.CaseId == substituteMember.CaseId &&
                            //  !x.IsRepresntor &&
                            x.TeamMemberType == substituteMember.TeamMemberType &&
                            x.teamMemberChangeType == TeamMemberChangeType.Main &&
                            !x.IsActive)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (originalMember == null)
                        return Result.Error(_sharedLocalizer["NotFoundOriginalMember"]);

                    // 3. Reverse activation: deactivate the substitute, re-activate the original
                    substituteMember.IsActive = false;
                    originalMember.IsActive = true;
                   
                    var oldcaseMemberProgress = substituteMember.CaseMemberProgress;

                    originalMember.CaseMemberProgress = oldcaseMemberProgress; // Restore progress if needed

                    if(oldcaseMemberProgress== CaseMemberProgress.InProgress)
                    {
                        substituteMember.CaseMemberProgress = CaseMemberProgress.Finished; // Reset progress for substitute
                    }

                    // 4. Bulk transfer permissions back from substitute ? original (single SQL UPDATE)
                    await _unitOfWork.Repository<CasePermission>()
                        .ExecuteUpdateAsync(x => x.CaseTeamMemberId == substituteMember.Id,
                            s => s.SetProperty(p => p.CaseTeamMemberId, originalMember.Id),
                            cancellationToken);

                    // 5. Bulk transfer newspapers back from substitute ? original (single SQL UPDATE)
                    await _unitOfWork.Repository<CaseNewsPaper>()
                        .ExecuteUpdateAsync(x => x.CaseTeamMemberId == substituteMember.Id,
                            s => s.SetProperty(n => n.CaseTeamMemberId, originalMember.Id),
                            cancellationToken);

                    // 6. Optionally add a CaseReferral note for the restored original member
                    if (request.Request.Note != null)
                    {
                        var restoredUserId = originalMember.UserId.GetValueOrDefault();

                        await _unitOfWork.Repository<CaseReferral>().AddAsync(new CaseReferral
                        {
                            Id = Guid.NewGuid(),
                            CaseId = originalMember.CaseId,
                            Note = request.Request.Note,
                            MemberAction = Domain.MemberAction.Referral,
                            UserId = restoredUserId,
                            TeamMemberType = originalMember.TeamMemberType,
                            FreomTeammemberType = await teamMemberRefeeral.GetRoleForLogiinUser(substituteMember.CaseId)
                        });
                    }

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitAsync();

                    var receivers = new List<string> { originalMember.UserId.GetValueOrDefault().ToString() };
                    if (receivers.Any())
                    {
                        await _notificationClient.SendManyNotifications(NotificationHelper.CreateCaseNotification(CaseNotificationType.ProcessAndCreateTeam, receivers, request.CaseId, null));
                    }

                    return Result<CancelActiveTeamMemberResponse>.Success(new CancelActiveTeamMemberResponse { }, _sharedLocalizer["UpdateSuccessfully"]);
                }
                catch (Exception)
                {
                    await _unitOfWork.RollbackAsync();
                    throw;
                }

            }
        }
    }
}
