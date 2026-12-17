using _4EPlatform.Application.ClientGrpc.User;

namespace _4EPlatform.Application.ClientGrpc.Lookup
{
    public class LookupClient : ILookupClient
    {
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceClient;
        private readonly ILogger<UserClient> _logger;

        public LookupClient(LookUpsService.LookUpsServiceClient lookUpsServiceClient, ILogger<UserClient> logger
            )
        {

            _lookUpsServiceClient = lookUpsServiceClient;
            _logger = logger;
        }
        public async Task<List<ResponseGetLookUpSecertLevelById>> GetListOfSecretLevelAsync(List<string> Ids)
        {
            try
            {
                if (Ids == null || !Ids.Any())
                {
                    return new List<ResponseGetLookUpSecertLevelById>();
                }
                var lookUpSecertLevelList = await _lookUpsServiceClient.GetListOfSecretLevelAsync(new RequestedLookUpList()
                {
                    LookUpId = { Ids }
                });
                var secertLevelByIds = lookUpSecertLevelList.LookUpData.ToList() ?? new List<ResponseGetLookUpSecertLevelById>();

                return secertLevelByIds;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return new List<ResponseGetLookUpSecertLevelById>();

            }
        }
        public async Task<List<ResponseGetLookUpById>> GetListLkAttachmentTypeAsync(List<string> Ids)
        {
            try
            {
                if (Ids == null || !Ids.Any())
                {
                    return new List<ResponseGetLookUpById>();
                }
                var lookUpList = await _lookUpsServiceClient.GetListLkAttachmentTypeAsync(new RequestedLookUpList()
                {
                    LookUpId = { Ids }
                });
                var lookUpByIds = lookUpList.LookUpData.ToList() ?? new List<ResponseGetLookUpById>();

                return lookUpByIds;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return new List<ResponseGetLookUpById>();

            }
        }


        public async Task<Guid?> GetDefaultUser(DefaultUserType? orgType, TeamMemberType? teamMemberType)
        {
            try
            {
                if (orgType == null || teamMemberType == null)
                {
                    return null;
                }
                var defaultUser = await _lookUpsServiceClient.GetDefaultUserAsync(new RequestedGetDefaultUser()
                {
                    OrgType = (int)orgType,
                    TeamMemberType = (int)teamMemberType
                });

                Guid.TryParse(defaultUser.UserId, out var defaultUserId);

                return defaultUserId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return null;

            }
        }
        public async Task<bool> CheckWeightLkSecret(string SubWeight, string MainWeight)

        {
            try
            {
                if (SubWeight == null || MainWeight == null)
                {
                    return false;
                }
                var request = new RequestCheckWeightLkSecret
                {
                    SubWeightId = SubWeight,
                    MainWeightId = MainWeight
                };
                var res = await _lookUpsServiceClient.CheckWeightLkSecretAsync(request);
                return res.IsSuccess;


            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return false;

            }
        }

        public async Task<List<ResponseGetLookUpSecertLevelById>> GetAllSecretLevelAsync()
        {
            var res = await _lookUpsServiceClient.GetAllSecretLevelAsync(new RequestedLookUpAll());


            return res.LookUpData.ToList();
        }


        public async Task<bool> CheckLkAttachmentTypeIdsAreFound(List<string> LkAttachmentTypeIds)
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
        public async Task<bool> CheckLkSecretLevelIdsAreFound(List<string> LkSecretLevelIds)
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
        public async Task<ResponseGetAllLookUps> GetSecretLevelsAsync(List<string> secretLevelIds)
        {
            try
            {
                if (secretLevelIds == null || !secretLevelIds.Any())
                {
                    return new ResponseGetAllLookUps();
                }

                var lookupRequest = new RequestedLookUpsLists();

                lookupRequest.LKSecretLevellId.AddRange(
                    secretLevelIds
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct());

                var response = await _lookUpsServiceClient.GetAllLookupsAsync(lookupRequest);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return new ResponseGetAllLookUps();
            }
        }

        public async Task<ResponseLookUpIdentityTypeList> GetIdentityTypeAsync()
        {
            try
            {
                var IdentityTypeList = await _lookUpsServiceClient.GetAllIdentityTypeAsync(new RequestedLookUpAll());
                return IdentityTypeList;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return new ResponseLookUpIdentityTypeList();
            }
        }
    }

}
