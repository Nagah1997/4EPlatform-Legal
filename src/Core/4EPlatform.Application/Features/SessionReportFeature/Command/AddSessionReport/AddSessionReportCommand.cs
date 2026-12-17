using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport
{
    public class AddSessionReportCommand : IRequest<Result<AddSessionReportResponse>>
    {
        public AddSessionReportRequest Request { get; set; }

        public AddSessionReportCommand(AddSessionReportRequest request)
        {
            Request = request;
        }
    }
}
