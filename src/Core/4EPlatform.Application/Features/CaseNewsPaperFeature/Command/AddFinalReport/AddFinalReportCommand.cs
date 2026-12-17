using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddFinalReport
{
    public class AddFinalReportCommand : IRequest<Result<AddFinalReportResponse>>
    {
        public AddFinalReportRequest Request { get; }
        public AddFinalReportCommand(AddFinalReportRequest request )
        {
            Request = request;
        }

    }
}
