using _4EPlatform.Application.IClientGrpc.Category;
using _4EPlatform.Application.Proto;

namespace _4EPlatform.Application.ClientGrpc.Category
{
    public class OpeningKeyClient : IOpeningKeyClient
    {
        private readonly OpeningKeysProtoServies.OpeningKeysProtoServiesClient _openingKeysProtoServiesClient;
        private readonly ILogger<OpeningKeyClient> _logger;

        public OpeningKeyClient(
            OpeningKeysProtoServies.OpeningKeysProtoServiesClient openingKeysProtoServiesClient,
            ILogger<OpeningKeyClient> logger)
        {
            _openingKeysProtoServiesClient = openingKeysProtoServiesClient;
            _logger = logger;
        }

        public async Task<List<OpeningKeyFileDataProto>> GetOpeningKeysByIds(List<string> openingKeyIds)
        {
            try
            {
                if (openingKeyIds == null || openingKeyIds.Count == 0)
                {
                    return [];
                }

                var request = new RequestGetOpeningKeysDataByIdsProto()
                {
                    Ids = { openingKeyIds }
                };

                var response = await _openingKeysProtoServiesClient.GetOpeningKeysDataByIdsAsync(request);

                return [.. response.OpeningKeysFileData];
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while fetching opening keys. Message:{Message}, StackTrace:{StackTrace}", ex.Message, ex.StackTrace);
                return [];
            }
        }

        public async Task<bool> CheckOpeningKeysIdsAreFound(List<string> OpeningKeysByIds)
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
        public async Task<List<OpeningKeyData>> GetOrCreateOpeningKeys(List<string> openingKeysNames)
        {
            try
            {
                if (openingKeysNames == null || openingKeysNames.Count == 0)
                    return [];

                var request = new GetOrCreateOpeningKeysRequest();

                request.OpeningKeysNames.AddRange(openingKeysNames);

                var response = await _openingKeysProtoServiesClient.GetOrCreateOpeningKeysAsync(request);

                return [.. response.OpeningKeys];
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting or creating opening keys.");

                return [];
            }
        }
    }
}