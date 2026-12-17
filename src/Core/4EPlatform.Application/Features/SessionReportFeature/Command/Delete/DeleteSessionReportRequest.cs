using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.Delete
{
    public class DeleteSessionReportRequest
    {
        public Guid SessionReportId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string Reason { get; set; }
    }
}
