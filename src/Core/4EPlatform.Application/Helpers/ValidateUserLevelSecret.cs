using _4EPlatform.Application.Helpers.Exceptions;

namespace _4EPlatform.Application.Helpers
{
    public class ValidateUserLevelSecret(
        IUnitOfWork _unitOfWork,
        ILookupClient _lookUpsServiceProto,
        IUserClient _userClient,
         IHttpContextAccessor _httpContextAccessor)
        : IValidateUserLevelSecret
    {
        private readonly Guid _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        private const string ForbiddenMessage = "YouDontHavePermissionToAccessThisCase";
        public async Task CheckSecretLevel(Guid CaseID)
        {
            var currentCaseSecretLevelId = await _unitOfWork.Repository<Case>()
                .GetAllAsNoTracking(a => a.Id == CaseID)
                .Select(a => a.LKSecertLevelId)
                .FirstOrDefaultAsync();

            if (currentCaseSecretLevelId == Guid.Empty)
                throw new ForbiddenException(ForbiddenMessage);

            var secretLevelList = await _lookUpsServiceProto.GetAllSecretLevelAsync();

            var secretLevelDict = secretLevelList
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            if (!secretLevelDict.TryGetValue(currentCaseSecretLevelId.ToString(), out var caseSecretLevel))
                throw new ForbiddenException(ForbiddenMessage);

            var userSecretLevels = await _userClient.GetUserSercertLevelIdsById(_loggedInUser.ToString());

            var userSecretLevelId = userSecretLevels?.FirstOrDefault();

            if (string.IsNullOrEmpty(userSecretLevelId))
                throw new ForbiddenException(ForbiddenMessage);

            if (!secretLevelDict.TryGetValue(userSecretLevelId, out var userSecretLevel))
                throw new ForbiddenException(ForbiddenMessage);

            if (userSecretLevel.Index < caseSecretLevel.Index)
                throw new ForbiddenException(ForbiddenMessage);
        }
    }
}
