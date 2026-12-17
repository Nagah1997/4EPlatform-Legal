using Ardalis.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.LookUps.LkCaseStatuses.Query.GetAll
{
    public class GetLkCaseStatusQuery : IRequest<Result<GetLK_LkCaseStatusResponse>>
    {
        public GetAllLkCaseStatusRequest requestdto { get; set; }

        public GetLkCaseStatusQuery(GetAllLkCaseStatusRequest Requestdto)
        {
            requestdto = Requestdto;
        }
    
    }
}
