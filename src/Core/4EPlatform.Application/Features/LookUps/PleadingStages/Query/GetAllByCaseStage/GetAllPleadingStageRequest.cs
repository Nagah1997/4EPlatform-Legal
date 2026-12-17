using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.LookUps.PleadingStages.Query.GetAllByCaseStage
{
    public class GetAllPleadingStageRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public Guid? LKCaseStatusId { get; set; }
    }
}
