using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases
{
    public class GetAllArchiveCasesQuery :IRequest<Result<GetAllArchiveCasesResponse>>
    {
        public GetAllArchiveCasesRequest Request { get; set; }
    }
}
