using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Domain.Models.CaseModels
{
    // ( Completed - Follow Uo ) Note
    public class TransactionAttachmentNote : AuditEntity<Guid>
    {
        public string? Note { get; set; }
        public Guid? CaseId { get; set; }
        public virtual Case? Case { get; set; }
        public CaseAttachmentType? CaseAttachmentType { get; set; }

        public virtual ICollection<AttachmentCase> AttachmentCases { get; set; } = new HashSet<AttachmentCase>();

    }
}
