
namespace _4EPlatform.Domain.Models.LookUps
{
    
    public class PleadingStage : AuditEntity<Guid>
    {
        //مرحلة الترافع
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; } = false;
        public pleadingType pleadingType { get; set; } 
        public PleadingData ? pleadingData { get; set; } //نوع بيانات 
        public bool IsExecution { get; set; } = false; // تحديد فريق العمل ترافع ام تنفيذ عندادخال فريق العمل
        public Guid? LKCaseStatusId { get; set; }
        public virtual LkCaseStatus? LKCaseStatus { get; set; }
        public virtual ICollection<CaseStage> CaseStages { get; set; } = new HashSet<CaseStage>();

    }
}
