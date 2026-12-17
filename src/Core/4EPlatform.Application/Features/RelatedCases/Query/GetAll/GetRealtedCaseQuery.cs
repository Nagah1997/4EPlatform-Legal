using _4EPlatform.Application.Features.LookUps.PleadingStages.Query.GetAllByCaseStage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.RelatedCases.Query.GetAll
{
    public class GetRealtedCaseQuery : IRequest<Result<GetRealtedCaseResponse>>
    {
        public GetAllRealtedCaseRequest requestdto { get; set; }

        public GetRealtedCaseQuery(GetAllRealtedCaseRequest Requestdto)
        {
            requestdto = Requestdto;
        }
    
    }
}
