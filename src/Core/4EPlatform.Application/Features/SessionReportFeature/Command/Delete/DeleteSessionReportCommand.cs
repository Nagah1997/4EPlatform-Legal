using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.Delete
{
    public class DeleteSessionReportCommand:IRequest<Result<DeleteSessionReportResponse>>
    {
        public DeleteSessionReportRequest Request { get; set; }

        public DeleteSessionReportCommand(DeleteSessionReportRequest request)
        {
            Request = request;
        }
    }
}
