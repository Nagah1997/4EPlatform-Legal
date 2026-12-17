using _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport;
using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.EditSessionReport
{
    public class EditSessionReportCommand : IRequest<Result<EditSessionReportResponse>>
    {
        public EditSessionReportRequest Request { get; set; }
        public Guid SessionReportId { get; set; }
        public EditSessionReportCommand(Guid SessionReportId, EditSessionReportRequest request)
        {
            Request = request;
           this.SessionReportId = SessionReportId;
        }
    }
  
}
