

namespace _4EPlatform.Application.Features.CaseOpeningKey.Command.Delete
{
    public class DeleteCaseOpeningKeyRequest
    {
        public Guid CaseId { get; set; }
        public List<Guid> OpeningKeyIds { get; set; } = new List<Guid>();
    }
}
