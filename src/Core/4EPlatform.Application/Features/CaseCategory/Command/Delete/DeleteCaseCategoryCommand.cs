

namespace _4EPlatform.Application.Features.CaseCategory.Command.Delete
{
    public class DeleteCaseCategoryCommand : IRequest<Result<DeleteCaseCategoryResponse>>
    {
        public DeleteCaseCategoryRequest Request { get; set; }

        public DeleteCaseCategoryCommand(DeleteCaseCategoryRequest request)
        {
            Request = request;
        }
    }
}
