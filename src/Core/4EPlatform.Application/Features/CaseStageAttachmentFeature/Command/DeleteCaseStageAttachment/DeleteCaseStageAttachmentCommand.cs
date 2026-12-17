namespace _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.DeleteCaseStageAttachment
{
    public class DeleteCaseStageAttachmentCommand : IRequest<Result<DeleteCaseStageAttachmentResponse>>
    {
        public DeleteCaseStageAttachmentRequest Request { get; set; }
        public DeleteCaseStageAttachmentCommand(DeleteCaseStageAttachmentRequest request)
        {
            Request = request;
        }
    }
}
