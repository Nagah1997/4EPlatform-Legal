using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId
{
    public class GetCaseStageByCaseIdDto
    {
        public Guid Id { get; set; }
        public PleadingStatus? PleadingStatus { get; set; } // حالة المرافعة
        public string? CaseNumber { get; set; }
        public TeamMemberType? CurrentTeamMemberType { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }

        public CaseStageStatus CaseStageStatus { get; set; }
        public string? JudgmentNumber { get; set; }
        public int? Index { get; set; }
        public bool IsExecution { get; set; }
        public Guid? ParentCaseStageId { get; set; }
        public CaseStageType CaseStageType { get; set; }
        public ExectionDocument? ExectionDocument { get; set; }
        public Guid? CaseId { get; set; }
        public Guid? LKPleadingStageId { get; set; }
        public Guid? LkCaseStatusId { get; set; }
        public Guid? CourtAreaId { get; set; }
        public bool IsClaimed { get; set; }
        public Guid? RegulatoryDurationId { get; set; }
        public string? JudgeName { get; set; }
        public bool IsDeletion { get; set; } //هل مشطوبة او لا
        public CourtAreaDto? CourtArea { get; set; }
        public PleadingCaseStageDto? PleadingStage { get; set; }
        public CaseStatusDto? CaseStatus { get; set; }
        public CaseStageExecutionDto? CaseStageExecution { get; set; }
        public RegulatoryDurationDto? RegulatoryDuration { get; set; }
        public List<CaseStageHistoryDto> CaseStageHistory { get; set; } = new(); // تاريخ المرحلة
        public List<CasePersonDto> CasePersons { get; set; } = new(); // الأشخاص المرتبطين بالمرحلة
        public List<CaseStageSessionDto> CaseStageSessions { get; set; } = new();
        public List<CaseStageAttachmentGroupDto> CaseStageAttachments { get; set; } = new List<CaseStageAttachmentGroupDto>();
        public List<CaseNewsPaperDto> CaseNewsPapers { get; set; } = new();
        public List<CaseNewsPaperDto> CourtReply { get; set; } = new();
        public List<TeamMemberDto> CaseTeamMembers { get; set; } = new();
    }
}
