using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.TeamMember.Query.GetAllByTeamMemberTypeWithDetails
{
    /// <summary>
    /// Retrieves all team members by the specified team member type, 
    /// including secret level info, vacations, and weights, with optional search and pagination.
    /// </summary>
    /// <param name="request">Query containing TeamMemberType, CaseId, Search, PageNumber, and PageSize</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result containing paginated list of team members with details</returns>
    /// <summary>
    /// Handler for processing <see cref="GetAllByTeamMemberTypeWithDetailsQuery"/> to fetch team members filtered by type with detailed user profiles.
    /// </summary>
    public class GetAllByTeamMemberTypeWithDetailsHandler(
        IUnitOfWork _unitOfWork,
        IUserClient _userClient,
        ILookupClient _lookupClient,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllByTeamMemberTypeWithDetailsQuery,
            Result<GetAllByTeamMemberTypeWithDetailsResponse>>
    {
        public async Task<Result<GetAllByTeamMemberTypeWithDetailsResponse>> Handle(
            GetAllByTeamMemberTypeWithDetailsQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                DateTime? fromDate;
                DateTime? toDate;

                if (request.CaseId.HasValue)
                {
                    var cause = await _unitOfWork.Repository<Case>()
                        .GetAllAsNoTracking(x => x.State != State.Deleted &&
                        x.Id == request.CaseId.Value)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (cause == null)
                        return Result<GetAllByTeamMemberTypeWithDetailsResponse>
                            .Success(new GetAllByTeamMemberTypeWithDetailsResponse(), _localizer["RetrievedSuccessfully"]);

                    fromDate = cause.CreatedOn;
                    toDate = cause.CreatedOn.AddMonths(6);
                }
                else
                {
                    fromDate = DateTime.Now;
                    toDate = DateTime.Now.AddMonths(6);
                }
                var responsePagination = new ResponsePagination();

                var membersQuery = _unitOfWork.Repository<CaseTeamMember>()
                    .GetAllAsNoTracking(x =>
                        x.State != State.Deleted &&
                        x.TeamMemberType == request.TeamMemberType)
                    .Include(x => x.Case);

                var groupedMembers = await membersQuery
                    .GroupBy(x => x.UserId)
                    .Select(g => new
                    {
                        UserId = g.Key,
                        MemberWeights = g.Sum(x => x.MemberWeight * x.Case.Weight / 100m),
                        PreviousExperience = g.Select(x => x.CaseId).Distinct().Count(),
                        AssigneeWeight =
                        g.Where(x => x.CaseId == request.CaseId)
                        .Select(x => (int?)x.MemberWeight)
                        .FirstOrDefault() ?? -1
                    })
                    .ToListAsync();

                //GetUserRole
                var roleType = request.TeamMemberType.ToString();
                var usersResponse = await _userClient.GetUsersByRoleTypeAsync(roleType);

                //GetSecretLevelsUsers
                var secretLevelIds = usersResponse.Users
                    .Where(u => !string.IsNullOrEmpty(u.SercertLevelId))
                    .Select(u => u.SercertLevelId)
                    .Distinct()
                    .ToList();

                var lookupResponse = await _lookupClient.GetSecretLevelsAsync(secretLevelIds);

                var secretLevelsDict = lookupResponse?.SecertLevelData?
                    .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase)
                    ?? new Dictionary<string, ResponseGetLookUpSecertLevelById>();

                //GetUserVacations
                var userIds = groupedMembers.Select(m => m.UserId.ToString()).ToList();
                var vacationsByUser = await _userClient.GetUserVacationsAsync(userIds, fromDate, toDate);

                var allMembersDto = new List<GetAllByTeamMemberTypeWithDetailsDto>();
                foreach (var user in usersResponse.Users)
                {
                    Guid.TryParse(user.UserId, out var userGuid);

                    var member = groupedMembers.FirstOrDefault(x => x.UserId == userGuid);
                    secretLevelsDict.TryGetValue(user.SercertLevelId, out var secretLevel);
                    vacationsByUser.TryGetValue(user.UserId, out var userVacations);

                    var fullName = $"{user.FirstName} {user.SecondName} {user.ThirdName} {user.FourthName}";

                    allMembersDto.Add(new GetAllByTeamMemberTypeWithDetailsDto
                    {
                        UserId = userGuid,
                        FullName = fullName,
                        Image = user.ImageUrl ?? "",
                        Email = user.Email ?? "",
                        TeamMemberType = request.TeamMemberType,

                        LKSecertLevelId = Guid.TryParse(user.SercertLevelId, out var secId) ? secId : Guid.Empty,
                        SecertLevelNameAr = secretLevel?.NameAr ?? "",
                        SecertLevelNameEn = secretLevel?.NameEn ?? "",

                        AssigneeWeight = member?.AssigneeWeight ?? -1,
                        MemberWeights = member?.MemberWeights != null ? (int?)member.MemberWeights : null,
                        PreviousExperience = member?.PreviousExperience ?? 0,

                        Vacations = userVacations?
                            .Select(v => new TeamMemberTypeWithDetailsVacationDto
                            {
                                StartDate = DateTime.TryParse(v.StartDate, out var s) ? s : null,
                                EndDate = DateTime.TryParse(v.EndDate, out var e) ? e : null,
                                Title = v.TitleName
                            }).ToList() ?? new List<TeamMemberTypeWithDetailsVacationDto>()
                    });
                }

                var filterDto = string.IsNullOrWhiteSpace(request.Search)
                    ? allMembersDto
                    : allMembersDto
                        .Where(x => x.FullName.Contains(request.Search, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                var totalItems = filterDto.Count;
                int pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
                int pageSize = request.PageSize < 1 ? 10 : request.PageSize;

                var pagedMembers = filterDto
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

                var response = new GetAllByTeamMemberTypeWithDetailsResponse
                {
                    PageSize = pageSize,
                    PageIndex = pageNumber,
                    TotalPages = totalPages,
                    TotalItems = totalItems,
                    Members = pagedMembers
                };

                return Result<GetAllByTeamMemberTypeWithDetailsResponse>
                    .Success(response, _localizer["RetrivedSuccessfully"]);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}