using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Domain.Models.LookUps
{
    public class ExecutionProccess : AuditEntity<Guid>
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public bool IsSeed { get; set; } = false;
        public virtual ICollection<CaseNewsPaper> CaseNewsPapers { get; set; } = new HashSet<CaseNewsPaper>();
    }
}
