using _4EPlatform.Application.Features.LookUps.LkCaseStatuses.Query.GetAll;
using Ardalis.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.LookUps.PleadingStages.Query.GetAllByCaseStage
{
    public class GetPleadingStageQuery : IRequest<Result<GetPleadingStageResponse>>
    {
        public GetAllPleadingStageRequest requestdto { get; set; }

        public GetPleadingStageQuery(GetAllPleadingStageRequest Requestdto)
        {
            requestdto = Requestdto;
        }
    
    
    }
}
