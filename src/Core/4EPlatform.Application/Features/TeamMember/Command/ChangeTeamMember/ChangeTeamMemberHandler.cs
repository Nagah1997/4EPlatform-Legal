using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.TeamMember.Command.ChangeTeamMember
{
    /// <summary>
    /// Handler for processing ChangeTeamMemberCommand requests.
    /// Validates user authorization, marks the old member as replaced, creates a new member
    /// with the same configuration, transfers permissions, and optionally adds a referral note.
    /// </summary>
    /// <summary>
    /// Handler for processing <see cref="ChangeTeamMemberCommand"/> to replace a legal team member with another user.
    /// </summary>
    public class ChangeTeamMemberHandler : IRequestHandler<ChangeTeamMemberCommand, Result<ChangeTeamMemberResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation loginUserValidation;
        private readonly INotificationClient _notificationClient;
        private readonly ITeamMemberRefeeral teamMemberRefeeral;
        private readonly IUserClient userClient;
        private readonly Guid _loggedInUser;

        /// <summary>
        /// Initializes a new instance of the ChangeTeamMemberHandler class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for database operations</param>
        /// <param name="sharedLocalizer">The string localizer for internationalization</param>
        /// <param name="loginUserValidation">The login user validation service</param>
        public ChangeTeamMemberHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer,
            ILoginUserValidation loginUserValidation, INotificationClient notificationClient,
            ITeamMemberRefeeral teamMemberRefeeral, 
            IUserClient userClient, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            this.loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
            this.teamMemberRefeeral = teamMemberRefeeral;
            this.userClient = userClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
        }

        public async Task<Result<ChangeTeamMemberResponse>> Handle(ChangeTeamMemberCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var repo = _unitOfWork.Repository<CaseTeamMember>();

                var IsLoginUserInTeamMebmerAndMainAndActive = repo.GetAllNoTracking()
                      .Any(loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request.CaseId));
                if (!IsLoginUserInTeamMebmerAndMainAndActive) return Result.Error("YouAreNotAuthorizedToPerformThisAction");

                var oldMember = await repo.GetAllAsTracking(x => x.Id == request.Request.CaseTeamMemberId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (oldMember == null) return Result.Error(_sharedLocalizer["NotFoundMember"]);


                //var newMember = await repo.GetAllAsTracking(x => x.UserId == request.Request.NewUserId && x.CaseId == request.CaseId).FirstOrDefaultAsync();

                //if (newMember == null)
                //{
                //    // Create new member
                //    newMember = new CaseTeamMember
                //    {
                //        CaseId = oldMember.CaseId,
                //        UserId = request.Request.NewUserId,
                //        Index = oldMember.Index,
                //        MemberWeight = oldMember.MemberWeight,
                //        TeamMemberType = oldMember.TeamMemberType,
                //        CaseMemberProgress = oldMember.CaseMemberProgress,
                //        IsRepresntor = oldMember.IsRepresntor,
                //        IsActive = oldMember.IsActive,
                //        teamMemberChangeType = Domain.TeamMemberChangeType.Main,
                //        StageTeamMemberType = oldMember.StageTeamMemberType
                //    };

                //    await repo.AddAsync(newMember);
                //}
                //else
                //{
                //    newMember.Index = oldMember.Index;
                //    newMember.CaseId = oldMember.CaseId;
                //    newMember.MemberWeight = oldMember.MemberWeight;
                //    newMember.TeamMemberType = oldMember.TeamMemberType;
                //    newMember.CaseMemberProgress = oldMember.CaseMemberProgress;
                //    newMember.IsRepresntor = oldMember.IsRepresntor;
                //    newMember.IsActive = true;
                //    newMember.teamMemberChangeType = Domain.TeamMemberChangeType.Main;
                //    newMember.StageTeamMemberType = oldMember.StageTeamMemberType;

                //    await repo.UpdateAsync(newMember);
                //    await _unitOfWork.SaveChangesAsync();
                //}

               var newMember = new CaseTeamMember
                {
                    CaseId = oldMember.CaseId,
                    UserId = request.Request.NewUserId,
                    Index = oldMember.Index,
                    MemberWeight = oldMember.MemberWeight,
                    TeamMemberType = oldMember.TeamMemberType,
                    CaseMemberProgress = oldMember.CaseMemberProgress,
                    IsRepresntor = oldMember.IsRepresntor,
                    IsActive = oldMember.IsActive,
                    teamMemberChangeType = Domain.TeamMemberChangeType.Main,
                    StageTeamMemberType = oldMember.StageTeamMemberType
                };

                await repo.AddAsync(newMember);
                if (!string.IsNullOrWhiteSpace(request.Request.Note))
                {

                    await _unitOfWork.Repository<CaseReferral>().AddAsync(new CaseReferral
                    {
                        Id = Guid.NewGuid(),
                        CaseId = oldMember.CaseId,
                        Note = request.Request.Note,
                        MemberAction = Domain.MemberAction.Referral,
                        UserId = request.Request.NewUserId,
                        TeamMemberType = newMember.TeamMemberType,
                        FreomTeammemberType = await teamMemberRefeeral.GetRoleForLogiinUser(oldMember.CaseId)
                    });
                }
                // Set old member as Replace
                oldMember.teamMemberChangeType = Domain.TeamMemberChangeType.Replace;
                oldMember.IsActive = false;
                //oldMember.IsRepresntor = true;


                    await repo.UpdateAsync(oldMember);

                    await _unitOfWork.SaveChangesAsync();

                    // 4. Bulk transfer permissions back from old → new (single SQL UPDATE)
                    await _unitOfWork.Repository<CasePermission>()
                        .ExecuteUpdateAsync(x => x.CaseTeamMemberId == oldMember.Id,
                        s => s.SetProperty(p => p.CaseTeamMemberId, newMember.Id),
                        cancellationToken);

                    // 5. Bulk transfer newspapers back from old → new (single SQL UPDATE)
                    await _unitOfWork.Repository<CaseNewsPaper>()
                        .ExecuteUpdateAsync(x => x.CaseTeamMemberId == oldMember.Id,
                           s => s.SetProperty(n => n.CaseTeamMemberId, newMember.Id),
                        cancellationToken);

                    await _unitOfWork.CommitAsync();
                   
                
                
                var result = Result<ChangeTeamMemberResponse>.Success(new ChangeTeamMemberResponse { TeamMemberId = newMember.Id }, _sharedLocalizer["UpdateSuccessfully"]);
                var receivers = new List<string> { newMember.UserId.GetValueOrDefault().ToString() };

            
                await SendDynamicNotifications(oldMember, newMember);
                return result;

            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();

                throw;
            }

        }

        private async Task SendDynamicNotifications(CaseTeamMember oldMember, CaseTeamMember newMember)
        {

            var Case = await _unitOfWork.Repository<Domain.Models.CaseModels.Case>()
                  .GetAllAsTracking(x => x.Id == oldMember.CaseId)
                  .Include(a => a.CasePersons)
                  .ThenInclude(a => a.Litigant)
                  .Include(a => a.CaseTeamMembers)
                  .AsSplitQuery()
                  .FirstOrDefaultAsync();

            if (Case == null) return;


            var creationDate = DateTime.Now;
            var EventDateString = creationDate.ToString("yyyy-MM-dd");
            var EventTimeString = creationDate.ToString("HH:mm");
            var Litigants = Case?.CasePersons.Select(a => a.Litigant.Name).ToList();
            var SummaryOfTheLawsuit = Case?.SummaryOfTheLawsuit;



            var users = await userClient.GetUsersByIds(new List<string> { oldMember.UserId.GetValueOrDefault().ToString(), newMember.UserId.GetValueOrDefault().ToString() });
            var oldUser = oldMember.UserId != null ?
               users.FirstOrDefault(a => oldMember.UserId.ToString().Equals(a.UserId, StringComparison.OrdinalIgnoreCase)) : null;

            var newUser = newMember.UserId != null ?
               users.FirstOrDefault(a => newMember.UserId.ToString().Equals(a.UserId, StringComparison.OrdinalIgnoreCase)) : null;

            var nameOfOldUser = oldUser != null ? $"{oldUser.FirstName} {oldUser.SecondName} {oldUser.ThirdName} {oldUser.FourthName}" : string.Empty;
            var nameOfNewUser = newUser != null ? $"{newUser.FirstName} {newUser.SecondName} {newUser.ThirdName} {newUser.FourthName}" : string.Empty;
            await _notificationClient.SendDynamicNotifications(new NotificationService.NotificationsDTO
            {
                ActionType = ActionType.ReplaceCaseTeamMember,
                CaseId = Case?.Id,
                Receivers = Case?.CaseTeamMembers.Where(a => a.IsActive == true).Select(a => a.UserId?.ToString() ?? Guid.Empty.ToString().ToLower()).ToList() ?? new List<string>() { },
                DynamicFields = new List<NotificationService.DynamicFields>
                {
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "رقم القضية",
                        FieldValue = Case.Code
                    },
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "تاريخ الحدث",
                        FieldValue =EventDateString,

                    },
                     new NotificationService.DynamicFields
                    {
                        FieldTitle = "وقت الحدث",
                        FieldValue =EventTimeString,

                    },
                       new NotificationService.DynamicFields
                    {
                        FieldTitle = "الأطراف",
                        FieldValue =String.Join(", ", Litigants),
                    },
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "ملخص القضية",
                        FieldValue = SummaryOfTheLawsuit,
                    },
                     new NotificationService.DynamicFields
                    {
                        FieldTitle = "اسم العضو السابق",
                        FieldValue = nameOfOldUser,
                    },
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "اسم العضو الجديد",
                        FieldValue = nameOfNewUser,
                    }
                }
            }, _loggedInUser);
        }
    }
}
