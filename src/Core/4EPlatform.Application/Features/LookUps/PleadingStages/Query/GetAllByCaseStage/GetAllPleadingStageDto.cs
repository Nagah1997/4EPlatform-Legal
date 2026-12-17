using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.LookUps.PleadingStages.Query.GetAllByCaseStage
{
    public class GetAllPleadingStageDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public Guid? LKCaseStatusId { get; set; }
        public bool IsExecution { get; set; }
        public bool IsSeed { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
