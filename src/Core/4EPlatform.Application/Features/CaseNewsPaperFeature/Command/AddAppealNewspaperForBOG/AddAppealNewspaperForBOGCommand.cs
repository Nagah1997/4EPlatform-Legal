using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddAppealNewspaperForBOG
{
    public class AddAppealNewspaperForBOGCommand : IRequest<Result<AddAppealNewspaperForBOGResponse>>
    {
        public AddAppealNewspaperForBOGRequest Request { get; set; }

        public AddAppealNewspaperForBOGCommand(AddAppealNewspaperForBOGRequest request)
        {
            Request = request;
        }
    }
}
