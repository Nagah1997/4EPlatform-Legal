
namespace _4EPlatform.Application.Features.CaseCategory.Query.GetAll
{
    public class GetAllCaseCategoryQuery : IRequest<Result<GetAllCaseCategoryResponse>>
    {
        public GetAllCaseCategoryQuery(GetAllCaseCategoryRequest request)
        {
            Request = request;
        }

        public GetAllCaseCategoryRequest Request { get; set; }
    }
}
