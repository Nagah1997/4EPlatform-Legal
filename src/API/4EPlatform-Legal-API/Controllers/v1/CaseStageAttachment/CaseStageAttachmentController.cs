using _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.AddCaseStageAttachment;
using _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.DeleteCaseStageAttachment;

namespace _4EPlatform_Legal_API.Controllers.v1.CaseStageAttachment
{
    /// <summary>
    /// API Controller for managing document attachments bound to specific case stages and stage sessions.
    /// </summary>
    public class CaseStageAttachmentController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Adds a new attachment (document) to a specific case stage or case stage session.
        /// </summary>
        /// <remarks>
        /// This endpoint uses [FromForm] because it handles file uploads. 
        /// If CaseStageSessionId is provided, the attachment will be linked to the session.
        /// Otherwise, it will only be linked to the case stage.
        /// </remarks>
        /// <param name="request">The form-data request containing the files and attachment metadata.</param>
        /// <returns>A success message upon successful upload and linkage.</returns>
        [HttpPost("AddCaseStageAttachment")]
        public async Task<Result<AddCaseStageAttachmentResponse>> AddCaseStageAttachment([FromForm] AddCaseStageAttachmentRequest request)
        {
            return await _mediator.Send(new AddCaseStageAttachmentCommand(request));
        }
        /// <summary>
        /// Deletes a case stage attachment using the provided attachment identifier.
        /// The operation performs a soft delete by marking the attachment state as Deleted
        /// after validating the request and checking user permissions.
        /// </summary>
        /// <param name="attachmentId">
        /// The unique identifier (GUID) of the case stage attachment to be deleted.
        /// </param>
        /// <returns>
        /// A <see cref="Result{T}"/> containing the result of the delete operation
        /// and a <see cref="DeleteCaseStageAttachmentResponse"/> object.
        /// </returns>
        [HttpDelete("DeleteCaseStageAttachment/{attachmentId}")]
        public async Task<Result<DeleteCaseStageAttachmentResponse>> DeleteCaseStageAttachment([FromRoute] Guid attachmentId)
        {
            var request = new DeleteCaseStageAttachmentRequest { AttachmentId = attachmentId };
            return await _mediator.Send(new DeleteCaseStageAttachmentCommand(request));
        }

    }
}
