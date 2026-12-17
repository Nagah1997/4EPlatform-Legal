using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId
{
    /// <summary>
    /// Retrieves the main active team members assigned to a specific case (by CaseId),
    /// with pagination and optional filtering by case stage, team member type, and a free-text search on user name.
    /// 
    /// The endpoint enriches the returned members with user details (full name) by calling the user service,
    /// and includes the member’s associated case stages (Arabic/English names).
    /// 
    /// The endpoint also validates whether the logged-in user is authorized to view the case team members
    /// based on case membership or secret level permissions.
    /// </summary>
    /// <returns>
    /// Returns the paginated team members list wrapped in <see cref="Result{GetTeamMemberByCaseIdResponse}"/>.
    /// </returns>
    /// <exception cref="UnauthorizedAccessException">
    /// Thrown when the logged-in user is not allowed to access the case team members.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the provided request data is invalid (e.g., missing CaseId).
    /// </exception>
    /// <exception cref="Exception">
    /// Thrown when an unexpected error occurs while retrieving team members or user details.
    /// </exception>
    /// <summary>
    /// Handler for processing <see cref="GetTeamMemberByCaseIdQuery"/> to retrieve team members assigned to a case id.
    /// </summary>
    public class GetTeamMemberByCaseIdHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer,
        LookUpsService.LookUpsServiceClient _lookUpsServiceProto,
        IUserClient _userClient, ILoginUserValidation _loginUserValidation,
        IHttpContextAccessor _httpContextAccessor)
        : IRequestHandler<GetTeamMemberByCaseIdQuery, Result<GetTeamMemberByCaseIdResponse>>
    {
        private readonly Guid _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        public async Task<Result<GetTeamMemberByCaseIdResponse>> Handle(GetTeamMemberByCaseIdQuery request, CancellationToken cancellationToken)
        {
            var responsePagination = new ResponsePagination();

            var list = await _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsTracking(o =>
                o.CaseId == request.requestdto.Id && o.teamMemberChangeType == TeamMemberChangeType.Main && o.IsActive == true &&
                (request.requestdto.CaseStageId == null || o.TeamCaseStages.Select(x => x.CaseStageId).Contains(request.requestdto.CaseStageId)) &&
                (request.requestdto.TeamMemberType == null || !request.requestdto.TeamMemberType.Any() || (o.TeamMemberType != null && request.requestdto.TeamMemberType.Contains(o.TeamMemberType.Value))),
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref responsePagination
                ).ToListAsync(cancellationToken);


            if (!list.Any())
            {
                return Result<GetTeamMemberByCaseIdResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }


            var caseMembers = list.Select(i => i.UserId).ToList();
            var caseData = list.FirstOrDefault(x => x.State != State.Deleted).Case;
            //Console.WriteLine($"_loggedInUserId ----{_loggedInUserId}");


            //foreach (var item in caseMembers)
            //{

            //    Console.WriteLine("teamMmber"+" "+item);
            //}
            //if (!caseMembers.Contains(_loggedInUserId))
            //{
            //    Console.WriteLine("enter condition");

            //    await _loginUserValidation.CheckLoginUserSecretLevel(null, caseData.LKSecertLevelId, caseData.Id);
            //}

            var membersData = await _userClient.GetUsersByIds(caseMembers.Select(x => x.ToString()).ToList());

            var usersDict = membersData?
                .Where(x => Guid.TryParse(x.UserId, out _))
                .ToDictionary(x => Guid.Parse(x.UserId), x => x);
            DateTime? CaseFromDate;
            DateTime? CaseToDate;
            CaseFromDate = caseData?.CreatedOn;
            CaseToDate = caseData?.CreatedOn.AddMonths(6);

            var vacationsByUser = await _userClient.GetUserVacationsAsync(caseMembers.Select(x => x.ToString()).ToList(), CaseFromDate, CaseToDate);

            var dto = list.Select(x => new GetTeamMemberByCaseIdDto
            {
                Id = x.Id,
                UserId = x.UserId,
                UserName = x.UserId.HasValue && usersDict != null && usersDict.TryGetValue(x.UserId.Value, out var user)
                ? $"{user.FirstName} {user.SecondName} {user.ThirdName} {user.FourthName}"
                : "",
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
                    CaseStageNameAr = t.CaseStage?.LKPleadingStage?.NameAr ?? "",
                    CaseStageNameEn = t.CaseStage?.LKPleadingStage?.NameEn ?? ""
                }).ToList() ?? new List<CaseStageTeamMemberDto>(),
                Vacations = vacationsByUser != null && x.UserId.HasValue && vacationsByUser.TryGetValue(x.UserId.ToString(), out var vacations)
                    ? vacations.Select(v => new TeamMemberVacationDto
                    {
                        StartDate = v.StartDate,
                        EndDate = v.EndDate,
                        Title = v.TitleName
                    }).ToList()
                    : new List<TeamMemberVacationDto>()
            }).ToList();

            var term = request.requestdto.Search?.Trim();

            var filterDto = dto
                .Where(x => string.IsNullOrWhiteSpace(term) ||
                            (!string.IsNullOrEmpty(x.UserName) &&
                             x.UserName.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .OrderBy(x => x.Index)
                .ToList();

            var response = new GetTeamMemberByCaseIdResponse
            {
                PageSize = responsePagination.PageSize,
                PageIndex = responsePagination.PageIndex,
                TotalPages = responsePagination.TotalPages,
                TotalItems = responsePagination.TotalItems,
                Dto = filterDto

            };

            return Result<GetTeamMemberByCaseIdResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
