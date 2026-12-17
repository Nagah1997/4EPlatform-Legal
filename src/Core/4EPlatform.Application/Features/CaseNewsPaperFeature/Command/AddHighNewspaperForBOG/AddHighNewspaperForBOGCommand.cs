using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForBOG
{
    public class AddHighNewspaperForBOGCommand : IRequest<Result<AddHighNewspaperForBOGResponse>>
    {
        public AddHighNewspaperForBOGRequest Request { get; set; }

        public AddHighNewspaperForBOGCommand(AddHighNewspaperForBOGRequest request)
        {
            Request = request;
        }
    }
}
