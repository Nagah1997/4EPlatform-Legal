
namespace _4EPlatform.Application.Features.CaseCategory.Command.Insert
{
    public class InsertCaseCategoryCommand : IRequest<Result<InsertCaseCategoryRespnse>>
    {
        public InsertCaseCategoryRequest Request { get; set; }

        public InsertCaseCategoryCommand(InsertCaseCategoryRequest request)
        {
            Request = request;
        }
    }
}
