namespace _4EPlatform.Application.Helpers.TeamMemberHelper
{

    public class TeamMemberRefeeral : ITeamMemberRefeeral
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;

        public TeamMemberRefeeral(IUnitOfWork unitOfWork, IHttpContextAccessor _httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        }

        public async Task<TeamMemberType?> GetRoleForLogiinUser(Guid caseId)
        {
            var CurrentUser = await _unitOfWork.Repository<CaseTeamMember>()
                                               .GetAllAsNoTracking(x => x.CaseId == caseId && x.UserId == _loggedInUser && x.CaseMemberProgress == CaseMemberProgress.InProgress)
                                               .OrderByDescending(x => x.Index)
                                               .Select(x => x.TeamMemberType)
                                               .FirstOrDefaultAsync();
            return CurrentUser;
        }

    }
}
