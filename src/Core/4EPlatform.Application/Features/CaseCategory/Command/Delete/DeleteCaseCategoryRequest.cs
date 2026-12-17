

namespace _4EPlatform.Application.Features.CaseCategory.Command.Delete
{
    public class DeleteCaseCategoryRequest
    {
        public Guid CaseId { get; set; }
        public List<Guid> CategoryIds { get; set; } = new List<Guid>();
    }
}
