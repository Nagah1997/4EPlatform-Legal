using _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.TeamMember.Query.UpdateAndGetPreviousPleadingTeam
{
    /// <summary>
    /// Handler for processing <see cref="UpdateAndGetPreviousPleadingTeamQuery"/> to update pleading team members and return previous team state.
    /// </summary>
    public class UpdateAndGetPreviousPleadingTeamHandler : IRequestHandler<UpdateAndGetPreviousPleadingTeamQuery, Result<GetTeamMemberByCaseIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IUserClient _userClient;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly Guid _loggedInUserId;
        private readonly INotificationClient _notificationClient;
        public UpdateAndGetPreviousPleadingTeamHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IUserClient userClient,
            ILoginUserValidation loginUserValidation,
            IHttpContextAccessor httpContextAccessor,
            INotificationClient notificationClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _userClient = userClient;
            _loginUserValidation = loginUserValidation;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _notificationClient = notificationClient;
        }

        public async Task<Result<GetTeamMemberByCaseIdResponse>> Handle(UpdateAndGetPreviousPleadingTeamQuery request, CancellationToken cancellationToken)
        {
            var expression= _loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request.Request.CaseId);
            var teamMember= _unitOfWork.Repository<CaseTeamMember>().GetAllAsNoTracking(expression).FirstOrDefault();
               
            if (teamMember == null)
              return Result<GetTeamMemberByCaseIdResponse>.Error(_sharedLocalizer["UnauthorizedAccess"]);

            // 1. Update CaseTeamMember StageTeamMemberType from Pleading to All using ExecuteUpdateAsync
            await _unitOfWork.Repository<CaseTeamMember>().ExecuteUpdateAsync(
                x => x.CaseId == request.Request.CaseId &&
                     x.teamMemberChangeType == TeamMemberChangeType.Main &&
                     x.StageTeamMemberType == StageTeamMemberType.Pleading,
                s => s.SetProperty(b => b.StageTeamMemberType, StageTeamMemberType.All),
                cancellationToken);
        
         
            // 2. Retrieve the Main team members for the case (replicating GetTeamMemberByCaseId logic)
            var teamMemberBDtos = await _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsTracking(o =>
                    o.CaseId == request.Request.CaseId &&
                    o.teamMemberChangeType == TeamMemberChangeType.Main &&
                   (o.TeamMemberType == TeamMemberType.LegalStudy ||
                    o.TeamMemberType == TeamMemberType.Legalparticipant ||
                    o.TeamMemberType == TeamMemberType.LegalCertified ||
                    o.TeamMemberType == TeamMemberType.LegalRepresntor)
                ).OrderBy(a=>a.Index)
                .Select(x=>new GetTeamMemberByCaseIdDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    ExternalUserName = x.ExternalUserName,
                    MemberWeight = x.MemberWeight,
                    TeamMemberType = x.TeamMemberType,
                    CaseMemberProgress = x.CaseMemberProgress,
                    IsRepresntor = x.IsRepresntor,
                    CaseId = x.CaseId,
                    IsActive = x.IsActive,
                    teamMemberChangeType = x.teamMemberChangeType,
                    Index = x.Index,
                    CaseStageTeamMemberDto = x.TeamCaseStages.Select(t => new CaseStageTeamMemberDto
                    {
                        CaseStageNameAr = t.CaseStage !=null ? t.CaseStage.LKPleadingStage != null ? t.CaseStage.LKPleadingStage.NameAr:string.Empty:string.Empty,
                        CaseStageNameEn = t.CaseStage != null ? t.CaseStage.LKPleadingStage != null ? t.CaseStage.LKPleadingStage.NameEn : string.Empty : string.Empty
                    }).ToList()
                })
                .ToListAsync(cancellationToken);
            if (!teamMemberBDtos.Any())
            {
                return Result<GetTeamMemberByCaseIdResponse>.Error(_sharedLocalizer["NotFound"]);
            }

            var caseMembers = teamMemberBDtos.Where(a=>a.UserId.HasValue).Select(i => i.UserId.ToString()).ToList();
            if (caseMembers == null || !caseMembers.Any()) return Result<GetTeamMemberByCaseIdResponse>.Error(_sharedLocalizer["NoUserIdsFound"]);
          
            // 4. Enrich with User Data
            var membersData = await _userClient.GetUsersByIds(caseMembers);
            var userDic = membersData.ToDictionary(x =>
            {
                Guid.TryParse(x.UserId, out var userId);
                return userId;

            }, x => x);
          
            foreach (var member in teamMemberBDtos)
            {
                member.UserName = GetUserFullName(member.UserId, userDic);
                member.ImageUrl = GetUserImageUrL(member.UserId, userDic);
            }
            var response = new GetTeamMemberByCaseIdResponse
            {
                Dto = teamMemberBDtos,
                TotalItems = teamMemberBDtos.Count,
                PageIndex = 1,
                PageSize = teamMemberBDtos.Count,
                TotalPages = 1
            };

            var result = Result<GetTeamMemberByCaseIdResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);

             if (caseMembers.Any())
            {
               await _notificationClient.SendManyNotifications(NotificationHelper.CreateCaseNotification(CaseNotificationType.GetAndUpdatePreviousPleadingTeam, caseMembers, request.Request.CaseId, null));
            }
            return result;
        }

        private string GetUserFullName(Guid? userId, Dictionary<Guid, ResponseGetUserById>? users)
        {
            if (userId == null || users == null) return null;
            var user = users.FirstOrDefault(x => x.Key == userId).Value ?? null;
            return user != null ? $"{user.FirstName} {user.SecondName} {user.ThirdName} {user.FourthName}" : null;
        }
        private string GetUserImageUrL(Guid? userId, Dictionary<Guid, ResponseGetUserById>? users)
        {
            if (userId == null || users == null) return null;
            var ImgUrl = users.FirstOrDefault(x => x.Key == userId).Value?.ImgUrl;
            return ImgUrl;
        }
    }
}
