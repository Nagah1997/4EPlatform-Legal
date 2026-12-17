using _4EPlatform.Application.Features.LookUps.LkCaseStatuses.Query.GetAll;
using _4EPlatForm.Infrastrucure.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.LookUps.PleadingStages.Query.GetAllByCaseStage
{
    public class GetPleadingStageResponse : ResponsePagination
    {
        public List<GetAllPleadingStageDto> dto { get; set; }
    
    }
}
