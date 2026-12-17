using _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.DeleteMemo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateLawsuitDetails
{
    public class UpdateCaseLawsuitDetailsCommand : IRequest<Result<UpdateCaseLawsuitDetailsResponse>>
    {
        public UpdateCaseLawsuitDetailsCommand(UpdateCaseLawsuitDetailsRequest request)
        {
            this.request = request;
        }

        public UpdateCaseLawsuitDetailsRequest request { get; set; }   

    }
}
