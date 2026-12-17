using _4EPlatform.Application.Helpers.Exceptions;
using System.Linq.Expressions;

namespace _4EPlatform.Application.Helpers.LoginUserValidation
{
    public class LoginUserValidation(
        IUnitOfWork _unitOfWork,
        ILookupClient _lookUpsServiceProto,
        IUserClient _userClient,
        IHttpContextAccessor _httpContextAccessor) : ILoginUserValidation
    {
        private readonly Guid _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        private const string ForbiddenMessage = "DontHavePermission";
        public async Task CheckLoginUserSecretLevel(List<ResponseGetLookUpSecertLevelById>? secretLevelList = null, Guid? CaseLKSecretLEvelId = null, Guid? CaseID = null)
        {
            if (CaseID != null)
            {
                CaseLKSecretLEvelId = await _unitOfWork.Repository<Case>()
                    .GetAllAsNoTracking(a => a.Id == CaseID)
                    .Select(a => a.LKSecertLevelId)
                    .FirstOrDefaultAsync();
            }

            if (CaseLKSecretLEvelId == null || CaseLKSecretLEvelId == Guid.Empty)
                throw new ForbiddenException(ForbiddenMessage);

            if (secretLevelList == null)
            {
                secretLevelList = await _lookUpsServiceProto.GetAllSecretLevelAsync();
            }

            var secretLevelDict = secretLevelList
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            if (!secretLevelDict.TryGetValue(CaseLKSecretLEvelId.ToString(), out var caseSecretLevel))
                throw new ForbiddenException(ForbiddenMessage);

            var userSecretLevels = await _userClient
                .GetUserSercertLevelIdsById(_loggedInUser.ToString());

            var userSecretLevelId = userSecretLevels?.FirstOrDefault();

            if (string.IsNullOrEmpty(userSecretLevelId))
                throw new ForbiddenException(ForbiddenMessage);

            if (!secretLevelDict.TryGetValue(userSecretLevelId, out var userSecretLevel))
                throw new ForbiddenException(ForbiddenMessage);

            if (userSecretLevel.Index < caseSecretLevel.Index)
                throw new ForbiddenException(ForbiddenMessage);
        }
        public Expression<Func<CaseTeamMember, bool>> IsLoginUserInTeamMebmerAndMainAndActive(Guid caseId)
         => x => x.UserId == _loggedInUser && x.CaseId == caseId && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive;
        public Expression<Func<CaseTeamMember, bool>> IsLoginUserInTeamMebmerAndMainAndActiveAndInProgress(Guid caseId)
         => x => x.UserId == _loggedInUser && x.CaseId == caseId && x.teamMemberChangeType == TeamMemberChangeType.Main &&
                x.IsActive && x.CaseMemberProgress == CaseMemberProgress.InProgress;

        public Expression<Func<CaseTeamMember, bool>> IsLoginUserInTeamMebmer(Guid caseId)
         => x => x.UserId == _loggedInUser && x.CaseId == caseId;
    }
}
