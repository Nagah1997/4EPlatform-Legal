using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseTap
{
    public class GetCaseTapQuery : IRequest<Result<GetCaseTapResponse>>
    {
        public GetCaseTapRequest Request { get; set; }

        public GetCaseTapQuery(GetCaseTapRequest request)
        {
            Request = request;
        }
    }
}
