using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.SessionModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace _4EPlatform.Domain.Models.CaseModels
{
    // مراحل القضية
    public class CaseStage : AuditEntity<Guid>
    {
        public string? CaseNumber  { get; set; }
        public CaseStageStatus CaseStageStatus { get; set; }
        public DateTime? FinishedDate { get; set; }
        public string? JudgmentNumber { get; set; } // رقم الحكم
        public string? FilePath { get; set; } // مسار الملف
        public string? FileName { get; set; }
        public int? Index { get; set; }
        public bool IsExecution { get; set; } = false; // هل المرحلة تنفيذية ام ترافع 
        public Guid? ParentCaseStageId { get; set; }
        public CaseStageType CaseStageType { get; set; } = CaseStageType.Main; // نوع المرحلة رئيسية او فرعية
        public ExectionDocument? ExectionDocument { get; set; } // سند التنفيذ
        public Guid? CaseId { get; set; }
        public virtual Case? Case { get; set; }
        public Guid? LKPleadingStageId { get; set; }
        public virtual PleadingStage? LKPleadingStage { get; set; } // مرحلة الترافع
        public Guid? LkCaseStatusId { get; set; }
        public virtual LkCaseStatus? LkCaseStatus { get; set; } // حالة القضية
        public virtual ICollection<TeamCaseStage> TeamCaseStages { get; set; } = new HashSet<TeamCaseStage>();
        public Guid? CourtAreaId { get; set; }
        public bool IsClaimed { get; set; } = true; 
        public Guid? RegulatoryDurationId { get; set; }
        public virtual  CourtArea ? CourtArea { get; set; }
        public bool IsDeletion { get; set; } = false;
        public string? JudgeName { get; set; }
        [ForeignKey("ParentCaseStageId")]
        public virtual CaseStage? ParentCaseStage { get; set; }
        public virtual RegulatoryDuration? RegulatoryDuration { get; set; }
        public virtual ICollection<History> CaseStageHistory { get; set; } = new HashSet<History>();
        public virtual ICollection<CaseNewsPaper> CaseNewsPapers { get; set; } = new HashSet<CaseNewsPaper>();
        public virtual ICollection<CaseStageSession> CaseStageSessions { get; set; } = new HashSet<CaseStageSession>();
        public virtual ICollection<CaseStageAttachment> CaseStageAttachments { get; set; } = new HashSet<CaseStageAttachment>();
        public virtual ICollection<CaseStageExecution> CaseStageExecutions { get; set; } = new HashSet<CaseStageExecution>();

    }
}
