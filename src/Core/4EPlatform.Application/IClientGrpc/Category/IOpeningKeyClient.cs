using _4EPlatform.Application.Proto;

namespace _4EPlatform.Application.IClientGrpc.Category
{
    public interface IOpeningKeyClient
    {
        Task<List<OpeningKeyFileDataProto>> GetOpeningKeysByIds(List<string> openingKeyIds);
        Task<bool> CheckOpeningKeysIdsAreFound(List<string> OpeningKeysByIds);


        Task<List<OpeningKeyData>> GetOrCreateOpeningKeys(List<string> openingKeysNames);

    }
}