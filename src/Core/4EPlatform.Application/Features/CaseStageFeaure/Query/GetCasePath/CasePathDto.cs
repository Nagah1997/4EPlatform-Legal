

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCasePath
{
    public class CasePathDto
    {
        public Guid CaseStageId { get; set; }
        public string? CaseNumber { get; set; }
        public Guid? CaseStatusId { get; set; }
        public string? CaseStatusNameAr { get; set; }
        public string? CaseStatusNameEn { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? Index { get; set; }
        public bool IsClaimed { get; set; }
        public Guid? LKPleadingStageId { get; set; }
        public string? LKPleadingStageNameAr { get; set; }
        public string? LKPleadingStageNameEn { get; set; }
        public string? DurationDays { get; set; }
        public List<NewsPaperData> NewsPaperData { get; set; } = new List<NewsPaperData>();

    }
    public class NewsPaperData
    {
        public Guid CaseNewsPaperId { get; set; }
        public string? NewsPaperName { get; set; }
        public string? NewsPaperFilePath { get; set; }
        public string? NewsPaperDescription { get; set; }
    }
}
