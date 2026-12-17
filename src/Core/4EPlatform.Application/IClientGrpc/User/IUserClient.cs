using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.IClientGrpc.User
{
    public interface IUserClient
    {
        public Task<List<ResponseGetUserById>> GetUsersByIds(List<string> userIds);
        Task<List<string>> GetUserSercertLevelIdsById(params string[] userId);
        Task<bool> CheckUserIdsAreFound(List<string> UserIds);
        Task<bool> CheckActionPermissionIdsAreFound(List<string> UserIds);

        Task<UserRoleTypeResponse> GetUsersByRoleTypeAsync(string roleType);
        Task<Dictionary<string, List<VacationProtoDto>>> GetUserVacationsAsync(IList<string> userIds, DateTime? fromDate = null, DateTime? toDate = null);

        Task<List<VacationProtoDto>> GetNexVacationsByUserIds(List<Guid> userIds);

        Task<List<Receivers>> ReceiversByUserIds(List<string> userIds);
    }
}
