using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Domain.Models.CaseModels
{
    public class CaseGeneralNote : AuditEntity<Guid>
    {
        public Guid CaseId { get; set; }
        public virtual Case Case { get; set; }
        public string Note {  get; set; }
        public TeamMemberType TeamMemberType { get; set; }
    }
}
