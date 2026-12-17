namespace _4EPlatform.Application.Features.LookUps.Courts.Query
{
    public class GetCourtByLKCaseDirectionIdResponse
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
    }
}