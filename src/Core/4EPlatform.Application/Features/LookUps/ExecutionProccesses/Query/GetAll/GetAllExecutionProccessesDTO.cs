

namespace _4EPlatform.Application.Features.LookUps.ExecutionProccesses.Query.GetAll
{
    public class GetAllExecutionProccessesDTO
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public DateTime CreateOn { get; set; }

    }
}
