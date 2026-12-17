using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Domain.Models.CaseModels
{
    public class CaseOpeningKey : AuditEntity<Guid>
    {
        public Guid OpeningKeyId { get; set; }
        public Guid CaseId { get; set; }
        public virtual Case Case { get; set; }

    }
}
