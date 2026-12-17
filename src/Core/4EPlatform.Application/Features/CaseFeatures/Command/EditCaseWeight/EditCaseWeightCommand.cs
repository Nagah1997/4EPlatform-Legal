

namespace _4EPlatform.Application.Features.CaseFeatures.Command.EditCaseWeight
{
    public class EditCaseWeightCommand : IRequest<Result<EditCaseWeightResponse>>
    {
        public EditCaseWeightRequest Request { get; set; }

        public EditCaseWeightCommand(EditCaseWeightRequest request)
        {
            Request = request;
        }
    }
}
