
namespace _4EPlatform.Application.Features.CaseFeatures.Command.InsertCaseDetails
{
    public class InsertCaseDetailsCommand : IRequest<Result<InsertCaseDetailsResponse>>
    {
        public InsertCaseDetailsRequest Request { get; set; }

        public InsertCaseDetailsCommand(InsertCaseDetailsRequest request)
        {
            Request = request;
        }
    }
}
