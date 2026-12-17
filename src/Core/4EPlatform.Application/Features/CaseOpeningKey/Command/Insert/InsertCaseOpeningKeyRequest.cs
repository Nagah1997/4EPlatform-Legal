

namespace _4EPlatform.Application.Features.CaseOpeningKey.Command.Insert
{
    public class InsertCaseOpeningKeyRequest
    {
        public Guid CaseId { get; set; }
        public List<Guid> OpeningKeyIds { get; set; } = new List<Guid>();
    }
}
