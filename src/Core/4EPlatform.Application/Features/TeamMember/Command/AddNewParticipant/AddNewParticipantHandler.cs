using _4EPlatform.Application.Helpers.LoginUserValidation;
using Microsoft.EntityFrameworkCore;
using System.Linq;

// We will add the Result namespace once we know it.
namespace _4EPlatform.Application.Features.TeamMember.Command.AddNewParticipant
{
    /// <summary>
    /// Handler for processing AddNewParticipantCommand requests.
    /// Validates user authorization, adds new participants to the case team with proper indexing,
    /// and updates subsequent participants' indices to maintain order.
    /// </summary>
    public class AddNewParticipantHandler : IRequestHandler<AddNewParticipantCommand, Result<AddNewParticipantResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loginUserId;
        private readonly ILoginUserValidation loginUserValidation;
        private readonly INotificationClient _notificationClient;
        
        /// <summary>
        /// Initializes a new instance of the AddNewParticipantHandler class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for database operations</param>
        /// <param name="sharedLocalizer">The string localizer for internationalization</param>
        /// <param name="httpContextAccessor">The HTTP context accessor for user information</param>
        /// <param name="loginUserValidation">The login user validation service</param>
        public AddNewParticipantHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor httpContextAccessor, ILoginUserValidation loginUserValidation, INotificationClient notificationClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loginUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            this.loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
        }

        /// <summary>
        /// Handles the <see cref="AddNewParticipantCommand"/> to add new participants to a case team.
        /// </summary>
        /// <param name="request">The request payload containing case id and new participant details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Result containing participant addition response.</returns>
        public async Task<Result<AddNewParticipantResponse>> Handle(AddNewParticipantCommand request, CancellationToken cancellationToken)
        {

            var repo = _unitOfWork.Repository<CaseTeamMember>();
            var IsLoginUserInTeamMebmerAndMainAndActive =  repo.GetAllNoTracking()
                .Any(loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request.CaseId));
                if (!IsLoginUserInTeamMebmerAndMainAndActive) return Result.Error("YouAreNotAuthorizedToPerformThisAction");

            int numNewParticipants = request.Request.Participants?.Count ?? 0;
            if (numNewParticipants == 0) return Result.Error(_sharedLocalizer["MustAddNewParticipants"]);

            var lastParticipant = await repo.GetAllAsNoTracking(x => x.CaseId == request.CaseId && x.TeamMemberType == Domain.TeamMemberType.Legalparticipant)
                .OrderByDescending(x => x.Index).FirstOrDefaultAsync(cancellationToken);

            if (lastParticipant == null) return Result.Error(_sharedLocalizer["NotFoundParticipant"]);

            int startIndex = lastParticipant.Index;
            int lasttIndex = startIndex;

            List<CaseTeamMember> caseTeamMembers = new List<CaseTeamMember>();

            for (int i = 0; i < numNewParticipants; i++)
            {
                var pt = request.Request.Participants[i];

                startIndex = startIndex + 1;

                var newMember = new CaseTeamMember
                {
                    CaseId = request.CaseId,
                    UserId = pt.UserId,
                    Index = startIndex,
                    IsActive = true,
                    TeamMemberType = Domain.TeamMemberType.Legalparticipant
                };
               
                if (pt.ActionPermissionIds != null && pt.ActionPermissionIds.Any())
                {
                    foreach (var pId in pt.ActionPermissionIds)
                    {
                        newMember.CasePermissions.Add(new CasePermission
                        {
                            CaseId = request.CaseId,
                            CaseTeamMemberId = newMember.Id,
                            ActionPermissionId = pId
                        });
                    }
                }

                caseTeamMembers.Add(newMember);
            }
            await repo.AddRangeAsync(caseTeamMembers);

            var subsequentParticipants = await repo.GetAllAsTracking(x => x.CaseId == request.CaseId && x.Index > lasttIndex)
                .ToListAsync(cancellationToken);

            int subPartIndex = caseTeamMembers.Select(a => a.Index).Order().Last();

            foreach (var subPart in subsequentParticipants)
            {
                subPartIndex = subPartIndex + 1;
                subPart.Index = subPartIndex;
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = Result<AddNewParticipantResponse>.Success(new AddNewParticipantResponse { }, _sharedLocalizer[""]);

            var receivers = caseTeamMembers.Select(a=>a.UserId.GetValueOrDefault().ToString()).ToList();

            if (receivers.Any())
            {
               await _notificationClient.SendManyNotifications(NotificationHelper.CreateCaseNotification(CaseNotificationType.AddNewParticipant, receivers, request.CaseId));
            }
            return result;
        }
    }
}