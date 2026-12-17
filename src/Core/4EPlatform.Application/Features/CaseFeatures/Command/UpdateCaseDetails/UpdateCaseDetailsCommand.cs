using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCaseDetails
{
    public class UpdateCaseDetailsCommand : IRequest<Result<UpdateCaseDetailsResponse>>
    {
        public UpdateCaseDetailsRequest Request { get; set; }

        public UpdateCaseDetailsCommand(UpdateCaseDetailsRequest request)
        {
            Request = request;
        }
    }
}
