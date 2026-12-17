using _4EPlatform.Application.Features.TeamMember.Query.GetTeamMembersForCaseProcess;

namespace _4EPlatform.Application.Features.TeamMember.Query.GetReplacementTeamMembers
{
    /// <summary>
    /// Retrieves replacement candidates for a specific team member in a case.
    /// </summary>
    /// <remarks>
    /// The handler performs the following steps:
    /// 1. Validates that the target member exists and is currently active.
    /// 2. Determines the eligible <see cref="StageTeamMemberType"/> types to search based on the target member's type:
    ///    - <b>Execution</b> → searches for inactive members of type <c>Execution</c> only.
    ///    - <b>Pleading</b> → searches for inactive members of type <c>Pleading</c> only.
    ///    - <b>All</b>      → searches for inactive members of types <c>All</c>, <c>Pleading</c>, and <c>Execution</c>.
    /// 3. Fetches inactive (<c>IsActive == false</c>) team members within the same case that match the eligible types.
    /// 4. Enriches each candidate with full user details, vacation schedule, workload weights,
    ///    previous experience, secret level, permissions — matching the response format of
    ///    <see cref="GetTeamMembersForProcessHandler"/>.
    /// </remarks>
    /// <summary>
    /// Handler for processing <see cref="GetReplacementTeamMembersQuery"/> to find eligible candidate users for member replacement.
    /// </summary>
    public class GetReplacementTeamMembersHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        IUserClient _userClient,
        ILookupClient _lookupClient)
        : IRequestHandler<GetReplacementTeamMembersQuery, Result<GetReplacementTeamMembersResponse>>
    {
        public async Task<Result<GetReplacementTeamMembersResponse>> Handle(
            GetReplacementTeamMembersQuery request,
            CancellationToken cancellationToken)
        {
            var targetMember = await _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsNoTracking(x =>
                    x.Id == request.TeamMemberId &&
                    x.State != State.Deleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (targetMember == null)
                return Result<GetReplacementTeamMembersResponse>.Error(
                    _sharedLocalizer["NotFound"]);

            if (!targetMember.IsActive)
                return Result<GetReplacementTeamMembersResponse>.Error(
                    _sharedLocalizer["MemberNotActive"]);

            var typesToSearch = targetMember.StageTeamMemberType switch
            {
                StageTeamMemberType.Execution => new HashSet<StageTeamMemberType> { StageTeamMemberType.Execution },

                StageTeamMemberType.Pleading => new HashSet<StageTeamMemberType> { StageTeamMemberType.Pleading },

                StageTeamMemberType.All =>
                    new HashSet<StageTeamMemberType>
                    {
                        StageTeamMemberType.All,
                        StageTeamMemberType.Pleading,
                        StageTeamMemberType.Execution
                    },

                _ => new HashSet<StageTeamMemberType>()
            };

            var replacementMembers = await _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsNoTracking(x =>
                    x.State != State.Deleted &&
                    x.CaseId == targetMember.CaseId &&
                    !x.IsActive &&
                    x.IsRepresntor &&
                    x.TeamMemberType == targetMember.TeamMemberType &&
                    typesToSearch.Contains(x.StageTeamMemberType) && x.teamMemberChangeType == TeamMemberChangeType.Replace)
                .ToListAsync(cancellationToken);

            if (!replacementMembers.Any())
                return Result<GetReplacementTeamMembersResponse>.Success(
                    new GetReplacementTeamMembersResponse(),
                    _sharedLocalizer["RetrievedSuccessfully"]);

            var caseData = await _unitOfWork.Repository<Domain.Models.CaseModels.Case>()
                .GetAllAsNoTracking(x => x.Id == targetMember.CaseId)
                .FirstOrDefaultAsync(cancellationToken);

            var fromDate = caseData?.CreatedOn;
            var toDate = fromDate?.AddMonths(6);

            var userIds = replacementMembers
                .Where(x => x.UserId.HasValue)
                .Select(x => x.UserId.Value.ToString())
                .Distinct()
                .ToList();

            var usersResponse = await _userClient.GetUsersByIds(userIds);
            var usersDict = usersResponse?
                .Where(x => Guid.TryParse(x.UserId, out _))
                .ToDictionary(x => Guid.Parse(x.UserId), x => x);

            var vacationsByUser = await _userClient.GetUserVacationsAsync(userIds, fromDate, toDate);

            var groupedMembers = await _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsNoTracking(x => x.State != State.Deleted)
                .Include(x => x.Case)
                .GroupBy(x => x.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    MemberWeights = g.Sum(x => x.MemberWeight * x.Case.Weight / 100m),
                    PreviousExperience = g.Select(x => x.CaseId).Distinct().Count()
                })
                .ToListAsync(cancellationToken);

            var secretLevelIds = usersResponse?
                .Where(x => !string.IsNullOrEmpty(x.LKLevelSecretId))
                .Select(x => x.LKLevelSecretId)
                .Distinct()
                .ToList();

            var lookupResponse = await _lookupClient.GetSecretLevelsAsync(secretLevelIds);
            var secretLevelsDict = lookupResponse?.SecertLevelData?
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase)
                ?? new Dictionary<string, ResponseGetLookUpSecertLevelById>();

            var teamMembersDto = replacementMembers.Select(member =>
            {
                var user = member.UserId.HasValue &&
                           usersDict != null &&
                           usersDict.TryGetValue(member.UserId.Value, out var u)
                           ? u : null;

                vacationsByUser.TryGetValue(member.UserId?.ToString() ?? "", out var userVacations);

                var memberStats = groupedMembers
                    .FirstOrDefault(x => x.UserId == member.UserId);

                secretLevelsDict.TryGetValue(user?.LKLevelSecretId ?? "", out var secretLevel);

                return new CaseTeamMemberDto
                {
                    Id = member.Id,
                    UserId = member.UserId ?? Guid.Empty,

                    FullName = user == null
                        ? ""
                        : $"{user.FirstName} {user.SecondName} {user.ThirdName} {user.FourthName}",

                    Image = user?.ImgUrl ?? "",
                    Email = user?.Email ?? "",

                    AssigneeWeight = member.MemberWeight,

                    MemberWeights = memberStats?.MemberWeights != null
                        ? (int?)memberStats.MemberWeights
                        : null,

                    PreviousExperience = memberStats?.PreviousExperience ?? 0,

                    LKSecertLevelId = Guid.TryParse(user?.LKLevelSecretId, out var secId)
                        ? secId
                        : Guid.Empty,

                    SecertLevelNameAr = secretLevel?.NameAr ?? "",
                    SecertLevelNameEn = secretLevel?.NameEn ?? "",

                    TeamMemberType = member.TeamMemberType,
                    StageTeamMemberType = member.StageTeamMemberType,
                    IsRepresntor = member.IsRepresntor,
                    IsActive = member.IsActive,

                    memberPremissions = member.CasePermissions
                        .Where(p => p.State != State.Deleted)
                        .Select(p => new TeamMembersForProcessmemberPremissionsDto
                        {
                            actionPermissionId = p.ActionPermissionId
                        }).ToList(),

                    Vacations = userVacations?
                        .Select(v => new TeamMembersForProcessVacationDto
                        {
                            StartDate = DateTime.TryParse(v.StartDate, out var s) ? s : null,
                            EndDate = DateTime.TryParse(v.EndDate, out var e) ? e : null,
                            Title = v.TitleName
                        }).ToList()
                        ?? new List<TeamMembersForProcessVacationDto>()
                };
            }).ToList();

            return Result<GetReplacementTeamMembersResponse>.Success(
                new GetReplacementTeamMembersResponse { ReplacementMembers = teamMembersDto },
                _sharedLocalizer["RetrivedSuccessfully"]);
        }
    }
}