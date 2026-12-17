using _4EPlatform.Application.Features.Attachmets.Query.GetAllRelatedAttachmentsByCaseId;
using _4EPlatform.Application.Features.Attachmets.Query.GetAllRelatedAttachmentsByNewsPaperIds;
using _4EPlatform.Application.Features.Cases.AttachmentCases.Commands.DeleteAttachmentCase;

namespace _4EPlatform_Legal_API.Controllers.v1.CaseAttachments
{
    /// <summary>
    /// API Controller for retrieving and soft-deleting case attachments.
    /// </summary>
    public class CaseAttachmentController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Retrieves all related attachments for a specific case id.
        /// </summary>
        /// <param name="CaseId">Unique case identifier.</param>
        /// <param name="query">Pagination parameters.</param>
        /// <returns>List of related case attachments.</returns>
        [HttpGet("GetAllRelatedCaseAttachments")]
        public async Task<Result<GetAllRelatedAttachmentsByCaseIdResponse>> GetAllRelatedCaseAttachments(Guid CaseId ,  [FromQuery] GetAllRelatedAttachmentsByCaseIdRequest query)
        {
            return await _mediator.Send(new GetAllRelatedAttachmentsByCaseIdQuery { CaseId = CaseId , Request = query});
        }

        /// <summary>
        /// Retrieves all related attachments filtered by newspaper ids list.
        /// </summary>
        /// <param name="request">Request containing newspaper ids.</param>
        /// <returns>List of related case attachments.</returns>
        [HttpPost("GetAllRelatedCaseAttachmentsByNewsPaperIds")]
        public async Task<Result<GetAllRelatedAttachmentsByCaseIdResponse>> GetAllRelatedCaseAttachmentsByNewsPaperIds([FromBody] GetAllRelatedAttachmentsByNewsPaperIdsRequest request)
        {
            return await _mediator.Send(new GetAllRelatedAttachmentsByNewsPaperIdsQuery(request));
        }

        /// <summary>
        /// Deletes a case attachment (Soft Delete) by setting its State to Deleted.
        /// </summary>
        [HttpDelete("{Id}")]
        public async Task<Result<DeleteAttachmentCaseResponse>> DeleteAttachmentCase(Guid Id)
        {
            return await _mediator.Send(new DeleteAttachmentCaseCommand(new DeleteAttachmentCaseRequest {Id=Id }));
        }
    }
}
