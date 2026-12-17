

namespace _4EPlatform.Application.Features.CaseOpeningKey.Query.GetAll
{
    public class GetAllCaseOpeningKeyDto
    {
        public Guid FileId { get; set; }
        public string? OpeningKeyFileName { get; set; }
        public List<OpeningKey> OpeningKeys { get; set; } = new List<OpeningKey>();
    }
    public class OpeningKey
    {
        public Guid OpeningKeyId { get; set; }
        public string Name { get; set; }
        public List<ClassificationsType> ClassificationsType { get; set; }
    }

}

