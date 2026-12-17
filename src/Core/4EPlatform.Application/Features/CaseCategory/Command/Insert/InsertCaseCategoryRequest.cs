

namespace _4EPlatform.Application.Features.CaseCategory.Command.Insert
{
    public class InsertCaseCategoryRequest
    {
        public Guid CaseId { get; set; }
        public List<Guid> CategoryIds { get; set; } = new List<Guid>();
    }
}
