using _4EPlatform.Application.Features.CaseFeatures.Command.ArchiveCase;
using _4EPlatform.Application.Features.CaseStageSession.Command.Remove;
using _4EPlatform.Application.Features.CaseStageSession.Command.UpdateTime;
using _4EPlatform.Application.Features.Referral.Command.CreateReferralNote;
using _4EPlatform.Application.Features.Referral.Query.GetReferralNotes;
using _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport;
using _4EPlatform.Application.Features.SessionReportFeature.Command.Delete;
using _4EPlatform.Application.Features.SessionReportFeature.Command.EditSessionReport;
using _4EPlatform.Application.Features.SessionReportFeature.Query.GetAllAttachementBySessionReportId;
using _4EPlatform.Application.Features.SessionReportFeature.Query.GetSessionReportById;

namespace _4EPlatform_Legal_API.Controllers.v1.SessionReport
{

    /// <summary>
    /// API Controller for managing session reports, report modifications, and attached documents.
    /// </summary>
    public class SessionReportController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Creates a new session report entry.
        /// </summary>
        /// <param name="request">Session report creation request payload.</param>
        /// <returns>Added session report result.</returns>
        [HttpPost("AddSessionReport")]
        public async Task<Result<AddSessionReportResponse>> AddSessionReport([FromBody] AddSessionReportRequest request)
        {
            return await _mediator.Send(new AddSessionReportCommand(request));
        }

        /// <summary>
        /// Edits an existing session report by report id.
        /// </summary>
        /// <param name="SessionReportId">Session report unique identifier.</param>
        /// <param name="request">Updated session report content.</param>
        /// <returns>Edit operation result.</returns>
        [HttpPut("Edit/{SessionReportId}")]
        public async Task<Result<EditSessionReportResponse>> Edit(Guid SessionReportId,[FromBody] EditSessionReportRequest request)
        {
            return await _mediator.Send(new EditSessionReportCommand(SessionReportId,request));
        }

        /// <summary>
        /// Deletes a session report by report id.
        /// </summary>
        /// <param name="sessionReportId">Session report unique identifier.</param>
        /// <returns>Delete operation result.</returns>
        [HttpDelete("DeleteSessionReport/{sessionReportId}")]
        public async Task<Result<DeleteSessionReportResponse>> DeleteSessionReport(Guid sessionReportId)
        {
            var request = new DeleteSessionReportRequest { SessionReportId = sessionReportId };
            return await _mediator.Send(new DeleteSessionReportCommand(request));
        }

        /// <summary>
        /// Retrieves a session report by its unique identifier.
        /// </summary>
        /// <param name="sessionReportId">Session report unique identifier.</param>
        /// <returns>Session report details.</returns>
        [HttpGet("GetSessionReportById/{sessionReportId}")]
        public async Task<Result<GetSessionReportByIdResponse>> GetSessionReportById(Guid sessionReportId)
        {
            var request = new GetSessionReportByIdRequest { SessionReportId = sessionReportId };
            return await _mediator.Send(new GetSessionReportByIdQuery(request));
        }

        /// <summary>
        /// Retrieves all attachments linked to a specific session report.
        /// </summary>
        /// <param name="sessionReportId">Session report unique identifier.</param>
        /// <returns>List of session report attachments.</returns>
        [HttpGet("GetAllAttachementBySessionReportId/{sessionReportId}")]
        public async Task<Result<GetAllAttachementBySessionReportIdResponse>> GetAllAttachementBySessionReportId(Guid sessionReportId)
        {
            var request = new GetAllAttachementBySessionReportIdRequest { SessionReportId = sessionReportId };
            return await _mediator.Send(new GetAllAttachementBySessionReportIdQuery(request));
        }
    }
}
