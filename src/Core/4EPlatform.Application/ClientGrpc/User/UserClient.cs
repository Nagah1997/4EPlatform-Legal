using System.Collections;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.ClientGrpc.User
{

    public class UserClient : IUserClient
    {
        private readonly UserProtoService.UserProtoServiceClient _userProtoServiceClient;
        private readonly ILogger<UserClient> _logger;
        private readonly SercertLevelUserProto.SercertLevelUserProtoClient _sercertLevelUserProtoClient;
        private readonly UserRoleTypeService.UserRoleTypeServiceClient _userRoleTypeProtoServiceClient;
        private readonly VacationsProtoService.VacationsProtoServiceClient _vacationProtoServiceClient;

        public UserClient(UserProtoService.UserProtoServiceClient userProtoServiceClient,
            ILogger<UserClient> logger
,
            SercertLevelUserProto.SercertLevelUserProtoClient sercertLevelUserProtoClient
,
            UserRoleTypeService.UserRoleTypeServiceClient userRoleTypeProtoServiceClient,
            VacationsProtoService.VacationsProtoServiceClient vacationProtoServiceClient)
        {
            _userProtoServiceClient = userProtoServiceClient;
            _logger = logger;
            _sercertLevelUserProtoClient = sercertLevelUserProtoClient;
            _userRoleTypeProtoServiceClient = userRoleTypeProtoServiceClient;
            _vacationProtoServiceClient = vacationProtoServiceClient;
        }
        public async Task<List<ResponseGetUserById>> GetUsersByIds(List<string> userIds)
        {
            try
            {
                if (userIds == null || !userIds.Any())
                {
                    return new List<ResponseGetUserById>();
                }
                var usersByIdsResponse = await _userProtoServiceClient.GetListOfUsersAsync(new RequestedUserList
                {
                    UserId = { userIds }
                });
                var userClientDtos = usersByIdsResponse.UserData.ToList() ?? new List<ResponseGetUserById>();

                return userClientDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return new List<ResponseGetUserById>();

            }
        }
        public async Task<List<string>> GetUserSercertLevelIdsById(params string[] userId)
        {
            try
            {
                var sercertLevelUsersByIdsResponse = await _sercertLevelUserProtoClient.GetSercertLevelUsersByIdsAsync(new GetSercertLevelUsersByIdsRequset { UserIds = { userId } });
                return sercertLevelUsersByIdsResponse.Users.Select(a => a.SercertLevelId).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing ( GetUserById ):{ex.Message}, StackTrace:{ex.StackTrace}");
                return new List<string>();
            }
        }
        public async Task<UserRoleTypeResponse> GetUsersByRoleTypeAsync(string roleType)
        {
            try
            {
                if (string.IsNullOrEmpty(roleType))
                {
                    return new UserRoleTypeResponse();
                }

                var request = new UserRoleTypeRequest
                {
                    RoleType = roleType
                };

                var response = await _userRoleTypeProtoServiceClient.GetUsersByRoleTypeAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing GetUsersByRoleTypeAsync: {ex.Message}, StackTrace: {ex.StackTrace}");
                return new UserRoleTypeResponse();
            }
        }
        public async Task<Dictionary<string, List<VacationProtoDto>>> GetUserVacationsAsync(IList<string> userIds, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                if (userIds == null || !userIds.Any())
                    return new Dictionary<string, List<VacationProtoDto>>(StringComparer.OrdinalIgnoreCase);

                var vacationRequest = new RequestGetVacationsByUserId
                {
                    FromDataTime = fromDate?.ToString() ?? "",
                    ToDataTime = toDate?.ToString() ?? ""
                };
                vacationRequest.UserId.AddRange(userIds.Where(id => !string.IsNullOrEmpty(id)));

                var vacationResponse = await _vacationProtoServiceClient.GetVacationsByUserIdAsync(vacationRequest);

                var result = vacationResponse?.Vacations?
                    .Where(v => !string.IsNullOrEmpty(v.UserId))
                    .GroupBy(v => v.UserId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.ToList(),
                        StringComparer.OrdinalIgnoreCase)
                    ?? new Dictionary<string, List<VacationProtoDto>>(StringComparer.OrdinalIgnoreCase);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching user vacations: {ex.Message}, StackTrace:{ex.StackTrace}");
                return new Dictionary<string, List<VacationProtoDto>>(StringComparer.OrdinalIgnoreCase);
            }
        }
        public async Task<bool> CheckUserIdsAreFound(List<string> UserIds)
        {
            try
            {
                return true;

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return false;

            }
        }

        public async Task<bool> CheckActionPermissionIdsAreFound(List<string> UserIds)
        {
            try
            {
                return true;

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return false;

            }
        }

        public async Task<List<VacationProtoDto>> GetNexVacationsByUserIds(List<Guid> userIds)
        {
            if (userIds == null || userIds.Count == 0)
                return new List<VacationProtoDto>() ;
           
          var response= await  _vacationProtoServiceClient
                .GetNexVacationsByUserIdsAsync(new RequestIds { UserId = { userIds.Select(a => a.ToString()) } });

            return response.Vacations.ToList()??new List<VacationProtoDto>();
        }

        public async Task<List<Receivers>> ReceiversByUserIds(List<string> userIds)
        {
            if (userIds == null || userIds.Count == 0)
                return new List<Receivers>();
            var usersByIdsResponse = await _userProtoServiceClient.GetListOfUsersAsync(new RequestedUserList
            {
                UserId = { userIds }
            });
            return usersByIdsResponse.UserData.Select(a=>new Receivers
            {
                UserId = Guid.Parse(a.UserId),
                Email = a.Email
            }).ToList() ?? new List<Receivers>();
        }
    }
}