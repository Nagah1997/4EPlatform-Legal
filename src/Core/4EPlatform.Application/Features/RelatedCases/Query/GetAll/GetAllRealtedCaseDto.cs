namespace _4EPlatform.Application.Features.RelatedCases.Query.GetAll
{
    public class GetAllRealtedCaseDto
    {
        public Guid Id { get; set; }
        public string? SummaryOfTheLawsuit { get; set; }
        public string? Code { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
