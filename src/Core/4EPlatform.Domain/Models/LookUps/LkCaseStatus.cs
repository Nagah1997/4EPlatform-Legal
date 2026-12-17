
namespace _4EPlatform.Domain.Models.LookUps
{
    public class LkCaseStatus : AuditEntity<Guid>
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; } = false;
        public bool IsHaveSession { get; set; } = false; // هل الحالة لها جلسات ام لا
        public PleadingStatus PleadingStatus { get; set; } // حالة المرافعة
        public ExecutionStatus ExecutionStatus { get; set; } // حالة التنفيذ
        public LkCaseStatusType ? LkCaseStatusType { get; set; }
        public virtual ICollection<PleadingStage> LKPleadingStages { get; set; } = new HashSet<PleadingStage>();
        public virtual ICollection<CaseStage> CaseStages { get; set; } = new HashSet<CaseStage>();
    }

}
