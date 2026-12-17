using _4EPlatform.Application.IClientGrpc.Defense;
using _4EPlatform.Application.Proto.LegalDefense;

namespace _4EPlatform.Application.ClientGrpc.Defense
{
    public class DefenseClient : IDefenseClient
    {

        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly LegalDefenceService.LegalDefenceServiceClient _defenceServiceClient;
        private readonly ILogger<DefenseClient> logger;

        public DefenseClient(IStringLocalizer<SharedResource> stringLocalizer, LegalDefenceService.LegalDefenceServiceClient defenceServiceClient, ILogger<DefenseClient> logger)
        {

            _stringLocalizer = stringLocalizer;
            _defenceServiceClient = defenceServiceClient;
            this.logger = logger;
        }
        public async Task<ResponseAddDefenceMessage> AddNewDefenseAsync(RequestedAddDefenceMessage request)
        {
            ResponseAddDefenceMessage ResponseAddDefenceMessage = new();
            try
            {
                ResponseAddDefenceMessage = await _defenceServiceClient.AddNewDefenceAsync(request);
                return ResponseAddDefenceMessage;
            }
            catch (Exception ex)
            {

                logger.LogError(ex, _stringLocalizer["AddDefensegRPCFailed"]);
                return new ResponseAddDefenceMessage
                {
                    IsSucces = false,
                    Message = ResponseAddDefenceMessage.Message != String.Empty ?ResponseAddDefenceMessage.Message :_stringLocalizer["AddDefensegRPCFailed"]
                };
            }
        }

        public async Task<GetDefencesByIdsResponse> GetDefencesByIds(RequestGetDefencesByIds request)
        {
           GetDefencesByIdsResponse Response = new();
            try
            {
                Response =  await _defenceServiceClient.GetDefencesByIdsAsync(request);
                return Response;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, _stringLocalizer["GetDefensegRPCFailed"]);
                return new GetDefencesByIdsResponse
                {
                    IsSucces = false,
                    Message = _stringLocalizer["GetDefensegRPCFailed"]
                };
            }

        }

        public async Task<GetDefencesByNewspaperIdResponse> GetDefencesByNewspaperId(RequestGetDefenseByNewspaperId request)
        {
            try
            {
                var response = await _defenceServiceClient.GetDefencesByNewspaperIdAsync(request);
                return response;
            }
            catch (Exception ex)
            {

                logger.LogError(ex, _stringLocalizer["GetDefensegRPCFailed"]);
                return new GetDefencesByNewspaperIdResponse
                {
                    IsSucces = false,
                    Message = _stringLocalizer["GetDefensegRPCFailed"]
                };
            }
        }
    }
}
