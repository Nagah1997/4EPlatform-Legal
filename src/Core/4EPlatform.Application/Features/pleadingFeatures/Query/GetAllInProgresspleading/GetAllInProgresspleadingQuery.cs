using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllInProgresspleading
{
    public class GetAllInProgresspleadingQuery : IRequest<Result<GetAllInProgresspleadingResponse>>
    {
        public GetAllInProgresspleadingRequest Request { get; set; }
    }
}
