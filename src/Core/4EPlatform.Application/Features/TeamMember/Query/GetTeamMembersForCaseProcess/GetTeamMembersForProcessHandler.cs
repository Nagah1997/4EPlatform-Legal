namespace _4EPlatform.Application.Features.TeamMember.Query.GetTeamMembersForCaseProcess
{
    /// <summary>
    /// Handler for processing <see cref="GetTeamMembersForProcessQuery"/> to retrieve active team member roles and process weights.
    /// </summary>
    public class GetTeamMembersForProcessHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        IUserClient _userClient,
        ILookupClient _lookupClient)
        : IRequestHandler<GetTeamMembersForProcessQuery, Result<GetTeamMembersForProcessResponse>>
    {
        /// <summary>
        /// Retrieves the team members involved in a case process based on the current stage,
        /// including user details, weights, roles, vacations, secret level, and experience.
        /// </summary>
        public async Task<Result<GetTeamMembersForProcessResponse>> Handle(
            GetTeamMembersForProcessQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var lastStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                    .GetAllAsNoTracking(x =>
                        x.CaseId == request.CaseId &&
                        x.CaseStageStatus == CaseStageStatus.Inprogress &&
                        x.LKPleadingStageId != null)
                    .Include(x => x.LKPleadingStage)
                    .Include(x => x.Case)
                    .OrderByDescending(x => x.CreatedOn)
                    .FirstOrDefaultAsync(cancellationToken);

                if (lastStage == null)
                    return Result<GetTeamMembersForProcessResponse>.Success(
                        new GetTeamMembersForProcessResponse(),
                        _sharedLocalizer["RetrivedSuccessfully"]);

                bool? isExecution = lastStage.LKPleadingStage?.IsExecution;

                var allowedTypes = (isExecution == true)
                    ? new HashSet<StageTeamMemberType> { StageTeamMemberType.All, StageTeamMemberType.Execution }
                    : new HashSet<StageTeamMemberType> { StageTeamMemberType.All, StageTeamMemberType.Pleading };

                var teamMembers = await _unitOfWork
                    .Repository<CaseTeamMember>()
                    .GetAllAsNoTracking(x =>
                        x.State != State.Deleted &&
                        x.CaseId == request.CaseId &&
                        allowedTypes.Contains(x.StageTeamMemberType))
                    .ToListAsync(cancellationToken);

                if (!teamMembers.Any())
                    return Result<GetTeamMembersForProcessResponse>.Success(
                        new GetTeamMembersForProcessResponse(),
                        _sharedLocalizer["RetrivedSuccessfully"]);

                var fromDate = lastStage.Case?.CreatedOn;
                var toDate = fromDate?.AddMonths(6);

                var userIds = teamMembers
                    .Where(x => x.UserId.HasValue)
                    .Select(x => x.UserId.Value.ToString().ToLower())
                    .Distinct()
                    .ToList();

                // Users info
                var usersResponse = await _userClient.GetUsersByIds(userIds);

                var usersDict = usersResponse?
                    .Where(x => Guid.TryParse(x.UserId, out _))
                    .ToDictionary(x => Guid.Parse(x.UserId), x => x);

                // User vacations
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

                // User SecretLevels
                var secretLevelIds = usersResponse?
                    .Where(x => !string.IsNullOrEmpty(x.LKLevelSecretId))
                    .Select(x => x.LKLevelSecretId)
                    .Distinct()
                    .ToList();

                var lookupResponse = await _lookupClient.GetSecretLevelsAsync(secretLevelIds);

                var secretLevelsDict = lookupResponse?.SecertLevelData?
                    .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase)
                    ?? new Dictionary<string, ResponseGetLookUpSecertLevelById>();

                var teamMembersDto = teamMembers.Select(member =>
                {
                    var user = member.UserId.HasValue &&
                               usersDict != null &&
                               usersDict.TryGetValue(member.UserId.Value, out var u)
                               ? u
                               : null;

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

                var dto = new GetTeamMembersForProcessDto
                {
                    CaseWeight = lastStage.Case?.Weight ?? 0,
                    TeamMembers = teamMembersDto
                };

                var response = new GetTeamMembersForProcessResponse
                {
                    teamMember = dto
                };

                return Result<GetTeamMembersForProcessResponse>.Success(
                    response,
                    _sharedLocalizer["RetrivedSuccessfully"]);
            }
            catch
            {
                throw;
            }
        }
    }
}