using _4EPlatform.Application.Features.LookUps.PleadingStages.Query.GetAllByCaseStage;
using _4EPlatForm.Infrastrucure.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.RelatedCases.Query.GetAll
{
    public class GetRealtedCaseResponse : ResponsePagination
    {
        public List<GetAllRealtedCaseDto> dto { get; set; }
    
    }
}
