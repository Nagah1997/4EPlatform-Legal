using System.ComponentModel.DataAnnotations.Schema;

namespace _4EPlatform.Domain.Models.CaseNewsPaperModels
{
    public class NewsPaperReply : AuditEntity<Guid>
    {
        public Guid? MainCaseNewsPaperId { get; set; }
        public Guid? ReplyCaseNewsPaperId { get; set; }

        [ForeignKey(nameof(MainCaseNewsPaperId))]
        public virtual CaseNewsPaper? MainCaseNewsPaper { get; set; }

        [ForeignKey(nameof(ReplyCaseNewsPaperId))]
        public virtual CaseNewsPaper? ReplyCaseNewsPaper { get; set; }
    }
}
