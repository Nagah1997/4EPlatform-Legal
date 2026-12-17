using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Domain.Models.LookUps
{
    public class RegulatoryDuration : AuditEntity<Guid>
    {
        //المدة النظامية
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public decimal NumberOfDays { get; set; }
        public  RegulatoryDurationType regulatoryDurationType { get; set; }
        public bool IsSeed { get; set; } = false;
        public virtual ICollection<CaseStage> CaseStages { get; set; } = new HashSet<CaseStage>();
    }
}
