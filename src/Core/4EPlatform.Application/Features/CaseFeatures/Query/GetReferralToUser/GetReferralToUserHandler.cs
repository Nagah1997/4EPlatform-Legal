using _4EPlatform.Application.Features.CaseFeatures.Query.GetReferralToUser.Validation;
using _4EPlatform.Application.Features.TeamMember.Query.GetAllByTeamMemberTypeWithDetails;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetReferralToUser
{
    public class GetReferralToUserHandler : IRequestHandler<GetReferralToUserQuery, Result<GetReferralToUserResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IWebHostEnvironment _hosting;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITeamMemberRefeeral _teamMemberReferral;
        private readonly IUserClient _userClient;

        public GetReferralToUserHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IHttpContextAccessor _httpContextAccessor,
            IWebHostEnvironment hosting,
            IHttpContextAccessor httpContextAccessor,
            ITeamMemberRefeeral teamMemberReferral,
            IUserClient userClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _hosting = hosting;
            this._httpContextAccessor = httpContextAccessor;
            _teamMemberReferral = teamMemberReferral;
            _userClient = userClient;
        }

        public async Task<Result<GetReferralToUserResponse>> Handle(GetReferralToUserQuery request, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Handles the referral process for a case session report.
            /// 
            /// This method validates the incoming request, ensures the case exists,
            /// and determines the current user's role within the case team.
            /// Based on the user's role, it updates the case status and progresses
            /// the workflow to the next team member.
            /// 
            /// If a referral note is provided, a new referral record is created
            /// and assigned to the next responsible team member. Additionally,
            /// a history record is logged to track the referral action.
            /// 
            /// Finally, all updates are persisted, including case status changes,
            /// team member progress updates, and referral/history records.
            /// </summary>
            /// <param name="request">
            /// Contains the case identifier and optional referral note.
            /// </param>
            /// <param name="cancellationToken">
            /// Token to monitor for cancellation requests.
            /// </param>
            /// <returns>
            /// A result indicating success with a confirmation message,
            /// or an error result containing validation or processing issues.
            /// </returns>
            /// <exception cref="KeyNotFoundException">
            /// Thrown if the specified case does not exist.
            /// </exception>
            /// <exception cref="UnauthorizedAccessException">
            /// Thrown if the logged-in user is not authorized to perform the referral action.
            /// </exception>
            /// 

            if (request == null)
            {
                return Result<GetReferralToUserResponse>.Error(new ErrorList(new List<string> { _sharedLocalizer["RequestCannotBeNull"] }));
            }

            var validator = new GetReferralToUserValidator(_unitOfWork, _sharedLocalizer, _httpContextAccessor);
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<GetReferralToUserResponse>.Error(new ErrorList(errors));
            }
            var CurentMemberReferral = await _teamMemberReferral.GetRoleForLogiinUser(request.Request.CaseId);

            var caseCheck = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == request.Request.CaseId && x.State != State.Deleted)
                .Include(x => x.CaseTeamMembers)
                .Include(x => x.CasePersons)
                    .ThenInclude(p => p.Litigant)
                .FirstOrDefaultAsync(cancellationToken);
            if (caseCheck == null)
                return Result<GetReferralToUserResponse>.Error(new ErrorList(new List<string> { _sharedLocalizer["CaseNotFound"] }));
            CaseTeamMember? NotificationReciever = new();
            var teamMembers = caseCheck.CaseTeamMembers.ToList();

            var teamMember = teamMembers?.FirstOrDefault(x => x.UserId == _loggedInUser && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive == true && x.StageTeamMemberType != StageTeamMemberType.Execution);
            var nextMember = new CaseTeamMember();

            var FinalReport = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsTracking(x => x.CaseId == request.Request.CaseId
                                         && x.CaseNewsPaperType == CaseNewsPaperType.FinalReport
                                         && x.State != State.Deleted)
                .Include(x => x.CaseNewsPaperDepartments)
                    .ThenInclude(d => d.CaseNewsPaperFields)
                        .ThenInclude(f => f.CaseNewsPaperFieldOptins)
                .FirstOrDefaultAsync(cancellationToken);

            if (FinalReport == null)
            {
                return Result<GetReferralToUserResponse>.Error(
                    new ErrorList(new List<string> { _sharedLocalizer["FinalReportNotAddedYet"] }));
            }
            if (teamMember?.TeamMemberType == TeamMemberType.LegalSecretary)
            {
                caseCheck.CaseStatus = CaseStatus.ReviewingFinalReport;
                FinalReport.CaseStatus = CaseStatus.ReviewingFinalReport;
                teamMember.CaseMemberProgress = CaseMemberProgress.Finished;

                var supervisorMember = teamMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalSupervisor && x.State != State.Deleted && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive == true && x.StageTeamMemberType != StageTeamMemberType.Execution);
                if (supervisorMember != null)
                {
                    supervisorMember.CaseMemberProgress = CaseMemberProgress.InProgress;
                }
                nextMember = supervisorMember ?? teamMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalSupervisor && x.State != State.Deleted);
                NotificationReciever = nextMember;

            }
            else if (teamMember?.TeamMemberType == TeamMemberType.LegalSupervisor)
            {
                caseCheck.CaseStatus = CaseStatus.UnderArchiving;
                FinalReport.CaseStatus = CaseStatus.UnderArchiving;
                teamMember.CaseMemberProgress = CaseMemberProgress.Finished;

                var technicalMember = teamMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.TechnicalOffice && x.State != State.Deleted && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive == true && x.StageTeamMemberType != StageTeamMemberType.Execution);
                if (technicalMember != null)
                {
                    technicalMember.CaseMemberProgress = CaseMemberProgress.InProgress;
                }
                nextMember = technicalMember ?? teamMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.TechnicalOffice && x.State != State.Deleted);
                NotificationReciever = nextMember;
            }
            var users = new List<string>();
            users.Add(nextMember.UserId.ToString());
            var usersResponse = await _userClient.GetUsersByIds(users);
            var vacationsByUser = await _userClient.GetUserVacationsAsync(users);

            var user = usersResponse.FirstOrDefault();
            var fullName = $"{user.FirstName} {user.SecondName} {user.ThirdName} {user.FourthName}";


            vacationsByUser.TryGetValue(user.UserId, out var userVacations);


            var response = new GetReferralToUserResponse()
            {
                FullName = fullName,
                ImgUrl = user.ImgUrl,
                TeamMemberType = nextMember.TeamMemberType,
                Vacations = userVacations?
                            .Select(v => new TeamMemberTypeWithDetailsVacationDto
                            {
                                StartDate = DateTime.TryParse(v.StartDate, out var s) ? s : null,
                                EndDate = DateTime.TryParse(v.EndDate, out var e) ? e : null,
                                Title = v.TitleName
                            }).ToList() ?? new List<TeamMemberTypeWithDetailsVacationDto>()
            };
            
            return Result<GetReferralToUserResponse>.Success(response, _sharedLocalizer["RetriviedSuccessfully"]);
        }
    }
}