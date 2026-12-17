using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.ImplementationFeatures.Query.GetAllArchiveImplementation
{
    public class GetAllArchiveImplementationQuery : IRequest<Result<GetAllArchiveImplementationResponse>>
    {
        public GetAllArchiveImplementationRequest Request { get; set; }
    }
}
