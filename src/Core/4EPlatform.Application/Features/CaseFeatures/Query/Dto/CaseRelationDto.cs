using _4EPlatform.Domain;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.Dto
{
    public class CaseRelationDto
    {
        public Guid Id { get; set; }
        public string RelatedReferenceId { get; set; }
        public CaseRelationReference CaseRelationReference { get; set; }
    }
}