using _4EPlatform.Application.Proto.LegalDefense;

namespace _4EPlatform.Application.IClientGrpc.Defense
{
    public interface IDefenseClient
    {
        Task<ResponseAddDefenceMessage> AddNewDefenseAsync(RequestedAddDefenceMessage request);
        Task<GetDefencesByNewspaperIdResponse> GetDefencesByNewspaperId(RequestGetDefenseByNewspaperId request);
        Task<GetDefencesByIdsResponse> GetDefencesByIds(RequestGetDefencesByIds request);

    }
}
