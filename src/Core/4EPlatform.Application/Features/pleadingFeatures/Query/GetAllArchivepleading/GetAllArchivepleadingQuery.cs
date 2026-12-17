using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllArchivepleading
{
    public class GetAllArchivepleadingQuery : IRequest<Result<GetAllArchivepleadingResponse>>
    {
        public GetAllArchivepleadingRequest Request { get; set; }
    }
}
