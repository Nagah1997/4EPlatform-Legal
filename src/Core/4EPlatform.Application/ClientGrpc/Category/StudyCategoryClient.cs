using _4EPlatform.Application.IClientGrpc.Category;
using _4EPlatform_studies_Aggregator.Protos.StudyCategories;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Logging;

namespace _4EPlatform.Application.ClientGrpc.Category
{
    public class StudyCategoryClient : IStudyCategoryClient
    {
        private readonly StudyCategoryProtoSevice.StudyCategoryProtoSeviceClient _studyCategoryProtoSeviceClient;
        private readonly ILogger<StudyCategoryClient> _logger;

        public StudyCategoryClient(
            StudyCategoryProtoSevice.StudyCategoryProtoSeviceClient studyCategoryProtoSeviceClient,
            ILogger<StudyCategoryClient> logger)
        {
            _studyCategoryProtoSeviceClient = studyCategoryProtoSeviceClient;
            _logger = logger;
        }

        public async Task<List<StudyCategoriesDataProto>> GetCategoriesByIds(List<string> categoryIds)
        {
            try
            {
                if (categoryIds == null || categoryIds.Count == 0)
                {
                    return [];
                }

                var request = new RequestGetStudyCategoriesByIdsProto()
                {
                    Ids = { categoryIds }
                };


                var response = await _studyCategoryProtoSeviceClient.GetCategoriesByIdAsync(request);

                return response.StudyCategories.ToList() ?? [];
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while fetching categories. Message:{Message}, StackTrace:{StackTrace}", ex.Message, ex.StackTrace);
                return [];
            }
        }

        public async Task<bool> CheckCategoriesIdsAreFound(List<string> CategoriesByIds)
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

    }
}