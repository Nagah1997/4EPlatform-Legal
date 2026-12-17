using _4EPlatform_studies_Aggregator.Protos.StudyCategories;

namespace _4EPlatform.Application.IClientGrpc.Category
{
    public interface IStudyCategoryClient
    {
        Task<List<StudyCategoriesDataProto>> GetCategoriesByIds(List<string> categoryIds);
        Task<bool> CheckCategoriesIdsAreFound(List<string> CategoriesByIds);
    }
}