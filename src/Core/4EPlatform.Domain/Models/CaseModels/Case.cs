
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Domain.Models.CaseModels
{
    // القضية
    public class Case : AuditEntity<Guid>
    {
        public string? SummaryOfTheLawsuit { get; set; } //dto
        public string? CaseName { get; set; }
        public string? LawsuitDescription { get; set; } // dto
        public Guid? LKSecertLevelId { get; set; } // dto
        public string? Attribution { get; set; } // أسانيد
        public string? TracsactionNumber { get; set; }
        public Guid? TransactionId { get; set; }
        public string? Code { get; set; }
        public int Weight { get; set; }
        public DateTime? LawsuitDate { get; set; }
        public virtual LawsuitType LKLawsuitType { get; set; }
        public string? Judgment { get; set; }
        public Guid? LKLawsuitTypeId { get; set; }
        public virtual CourtType LKCourtType { get; set; }
        public Guid? LKCourtTypeId { get; set; } //المحكمة
        public CaseStatus CaseStatus { get; set; }
        public PleadingStatus PleadingStatus { get; set; } // حالة المرافعة
        public ExecutionStatus ExecutionStatus { get; set; } // حالة التنفيذ
        public Guid? RegulatoryDurationId { get; set; }
        public virtual RegulatoryDuration RegulatoryDuration { get; set; }
        public DateTime? FromRegulatoryDuration { get; set; }
        public DateTime? ToRegulatoryDuration { get; set; }
        public bool? IsClaimed { get; set; } = true;  //  مدعي عليه او مدعي
        public bool IsFinished { get; set; } = false;

        public DateTime ? ArchiveData { get; set; }
        public virtual ICollection<CaseStage> CaseStages { get; set; } = new HashSet<CaseStage>(); //dto
        public virtual ICollection<AttachmentCase> AttachmentCases { get; set; } = new HashSet<AttachmentCase>(); // dto
        public virtual ICollection<CaseReferral> CaseReferrals { get; set; } = new HashSet<CaseReferral>(); //dto
        public virtual ICollection<CaseTeamMember> CaseTeamMembers { get; set; } = new HashSet<CaseTeamMember>();
        public virtual ICollection<LawsuitRequest> LawsuitRequests { get; set; } = new HashSet<LawsuitRequest>(); // dto
        public virtual ICollection<CaseCategory> CaseCategories { get; set; } = new HashSet<CaseCategory>(); //dto
        public virtual ICollection<CaseRelation> CaseRelations { get; set; } = new HashSet<CaseRelation>(); //dto
        public virtual ICollection<CaseOpeningKey> CaseOpeningKeys { get; set; } = new HashSet<CaseOpeningKey>(); // dto
        public virtual ICollection<CasePerson> CasePersons { get; set; } = new HashSet<CasePerson>();
        public virtual ICollection<CasePermission> CasePermissions { get; set; } = new HashSet<CasePermission>();
        public virtual ICollection<CaseNewsPaper> CaseNewsPapers { get; set; } = new HashSet<CaseNewsPaper>();
        public virtual ICollection<History> Histories { get; set; } = new HashSet<History>();
        public virtual ICollection<TransactionAttachmentNote> TransactionAttachmentNotes { get; set; } = new HashSet<TransactionAttachmentNote>();
        public virtual ICollection<CaseGeneralNote> CaseGeneralNotes { get; set; } = new HashSet<CaseGeneralNote>();



    }
}
