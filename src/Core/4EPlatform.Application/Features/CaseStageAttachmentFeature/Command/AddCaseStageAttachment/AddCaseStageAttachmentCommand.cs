namespace _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.AddCaseStageAttachment
{
    public class AddCaseStageAttachmentCommand : IRequest<Result<AddCaseStageAttachmentResponse>>
    {
        public AddCaseStageAttachmentRequest Request { get; set; }
        public AddCaseStageAttachmentCommand(AddCaseStageAttachmentRequest request)
        {
            Request = request;
        }
    }
}
