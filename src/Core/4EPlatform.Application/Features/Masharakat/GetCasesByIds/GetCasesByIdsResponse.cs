namespace _4EPlatform.Application.Features.Masharakat.GetCasesByIds
{
    public class GetCasesByIdsResponse
    {
        public string Id { get; set; }
        public string? TransactionNumber { get; set; }
        public string Code { get; set; }
        public string? CaseName { get; set; }
        public int? PleadingType { get; set; }
        public string? LKSecertLevelId { get; set; }
    }
}
