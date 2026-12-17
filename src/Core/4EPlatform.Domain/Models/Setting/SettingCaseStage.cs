
using System.ComponentModel.DataAnnotations.Schema;

namespace _4EPlatform.Domain.Models.Setting
{
    public class SettingCaseStage :AuditEntity<Guid>
    {
        public Guid? FormCaseStatusId { get; set; }  
        public Guid? ToCaseStatusId { get; set; }
        public Guid? FormPleadingStageId { get; set; }
        public Guid? ToPleadingStageId { get; set; }
       // public Guid? RegulatoryDurationId { get; set; }
 
        public bool IsNewsPaperSatuts { get; set; }
        //public SessionResult SessionResult { get; set; } // نتيجة الجلسة
        //public CaseResult? CaseResult { get; set; } // نتيجة القضية
        //public JudgmentStatus? JudmentStatus { get; set; } // نتيجة القضية
        //public bool IsPeroidFinsh { get; set; }
        public bool IsSeed {  get; set; }

        [ForeignKey(nameof(FormCaseStatusId))]
        public virtual LkCaseStatus? FormCaseStatus { get; set; }

        [ForeignKey(nameof(ToCaseStatusId))]
        public virtual LkCaseStatus? ToCaseStatus { get; set; }

        [ForeignKey(nameof(FormPleadingStageId))]
        public virtual PleadingStage? FormPleadingStage { get; set; }
        [ForeignKey(nameof(ToPleadingStageId))]
        public virtual PleadingStage? ToPleadingStage { get; set; }

        //[ForeignKey(nameof(RegulatoryDurationId))]
        //public virtual RegulatoryDuration? RegulatoryDuration { get; set; }



    }
}
