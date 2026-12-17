using _4EPlatform.Domain;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.Dto
{
    public class CaseOpeningKeyDto
    {
        public Guid Id { get; set; }
        public string? OpeningKeyFileName { get; set; }
        public List<CaseOpeningKeyItemDto> OpeningKeys { get; set; } = [];
    }

    public class CaseOpeningKeyItemDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public List<ClassificationsType> ClassificationsType { get; set; } = [];
    }
}