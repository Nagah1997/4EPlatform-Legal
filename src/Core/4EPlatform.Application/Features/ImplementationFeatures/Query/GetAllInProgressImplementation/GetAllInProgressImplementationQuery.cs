using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.ImplementationFeatures.Query.GetAllInProgressImplementation
{
    public class GetAllInProgressImplementationQuery : IRequest<Result<GetAllInProgressImplementationResponse>>
    {
        public GetAllInProgressImplementationRequest Request { get; set; }
    }
}
