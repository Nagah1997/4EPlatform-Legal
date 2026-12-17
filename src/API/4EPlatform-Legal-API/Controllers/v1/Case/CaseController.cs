using _4EPlatform.Application.Features.ArchiveNewsPaper.Command;
using _4EPlatform.Application.Features.ArchiveNewsPaperTest.Command;
using _4EPlatform.Application.Features.CaseFeatures.Command.AddCaseGeneralNote;
using _4EPlatform.Application.Features.CaseFeatures.Command.ArchiveCase;
using _4EPlatform.Application.Features.CaseFeatures.Command.CreateFullCase;
using _4EPlatform.Application.Features.CaseFeatures.Command.DeleteCaseGeneralNote;
using _4EPlatform.Application.Features.CaseFeatures.Command.EditCaseGeneralNote;
using _4EPlatform.Application.Features.CaseFeatures.Command.EditCaseSecretLevel;
using _4EPlatform.Application.Features.CaseFeatures.Command.EditCaseWeight;
using _4EPlatform.Application.Features.CaseFeatures.Command.ExecutionCase;
using _4EPlatform.Application.Features.CaseFeatures.Command.InsertCaseDetails;
using _4EPlatform.Application.Features.CaseFeatures.Command.ReferralCase;
using _4EPlatform.Application.Features.CaseFeatures.Command.ReturnCase;
using _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCaseDetails;
using _4EPlatform.Application.Features.CaseFeatures.Command.UpdateJudgment;
using _4EPlatform.Application.Features.CaseFeatures.Command.UpdateLawsuitDetails;
using _4EPlatform.Application.Features.CaseFeatures.Query.DynmaicCase;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllCasesForDashboard;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllGeneralNotes;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllInProgressCases;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseDetailsForTeamProcessing;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseTap;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetGeneralNoteById;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetLawsuitFileByCaseId;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetReferralToUser;
using _4EPlatform.Application.Features.CaseFeatures.Query.TeamExecutionExist;
using _4EPlatform.Application.IClientGrpc.NotificationClient;
using _4EPlatform.Domain;
using _4EPlatform.Domain.Models.CaseModels;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform_Legal_API.Controllers.v1.Case
{

    /// <summary>
    /// API Controller for managing legal case records, lifecycle states, notes, judgments, and team assignments.
    /// </summary>
    public class CaseController : BaseController
    {
        private IMediator _mediator;
        private INotificationClient _notificationClient;
        public CaseController(IMediator mediator, INotificationClient notificationClient)
        {
            _mediator = mediator;
            _notificationClient = notificationClient;
        }

        /// <summary>
        /// Retrieves full details of a specific legal case by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the case.</param>
        /// <returns>A result containing detailed case information.</returns>
        [HttpGet("GetCaseById")]
        public async Task<Result<GetCaseByIdResponse>> GetCaseById([FromQuery] Guid id)
        {
            return await _mediator.Send(new GetCaseByIdQuery(id));
        }

        /// <summary>
        /// Retrieves a paginated list of incoming case studies.
        /// </summary>
        /// <param name="dto">The request parameters containing pagination and filter criteria.</param>
        /// <returns>A list of incoming cases.</returns>
        [HttpGet("Incoming")]
        public async Task<Result<GetAllCasesCommingResponse>> GetAllIncomingStudies([FromQuery] GetAllCasesCommingRequest dto)
        {
            return await _mediator.Send(new GetAllCasesCommingQuery { Request = dto });
        }

        /// <summary>
        /// Retrieves a paginated list of in-progress cases.
        /// </summary>
        /// <param name="dto">The request parameters containing pagination and filter criteria.</param>
        /// <returns>A list of in-progress cases.</returns>
        [HttpGet("InProgress")]
        public async Task<Result<GetAllInProgressCasesResponse>> GetAllInProgressCases([FromQuery] GetAllInProgressCasesRequest dto)
        {
            return await _mediator.Send(new GetAllInProgressCasesQuery { Request = dto });
        }

        /// <summary>
        /// Retrieves a paginated list of archived cases.
        /// </summary>
        /// <param name="dto">The request parameters containing pagination and filter criteria.</param>
        /// <returns>A list of archived cases.</returns>
        [HttpGet("InArchive")]
        public async Task<Result<GetAllArchiveCasesResponse>> GetAllArchiveCases([FromQuery] GetAllArchiveCasesRequest dto)
        {
            return await _mediator.Send(new GetAllArchiveCasesQuery { Request = dto });
        }

        /// <summary>
        /// Retrieves tab-specific details for a case based on requested view.
        /// </summary>
        /// <param name="dto">The request parameters for case tab view.</param>
        /// <returns>Case tab details.</returns>
        [HttpGet("GetCaseTap")]
        public async Task<Result<GetCaseTapResponse>> GetCaseTap([FromQuery] GetCaseTapRequest dto)
        {
            return await _mediator.Send(new GetCaseTapQuery(dto));
        }

        /// <summary>
        /// Returns paginated unfinished cases for dashboard display.
        /// </summary>
        [HttpGet("GetAllCasesForDashboard")]
        public async Task<Result<GetAllCasesForDashboardResponse>> GetAllCasesForDashboard([FromQuery] GetAllCasesForDashboardRequest request)
        {
            return await _mediator.Send(new GetAllCasesForDashboardQuery { Request = request });
        }

        /// <summary>
        /// Retrieves case details required for legal team formation and processing.
        /// </summary>
        /// <param name="request">The request payload containing case identifier.</param>
        /// <returns>Case details for team formation.</returns>
        [HttpGet("GetCaseDetailsForTeamFormation")]
        public async Task<Result<GetCaseDetailsForTeamProcessingResponse>> GetCaseDetailsForTeamFormation([FromQuery] GetCaseDetailsForTeamProcessingRequest request)
        {
            return await _mediator.Send(new GetCaseDetailsForTeamProcessingQuery(request));
        }

        /// <summary>
        /// Updates the general details of an existing case.
        /// </summary>
        /// <param name="request">The updated case details and optional attachment files.</param>
        /// <returns>A result containing updated case details.</returns>
        [HttpPut("EditCaseDetails")]
        public async Task<Result<UpdateCaseDetailsResponse>> EditCaseDetails([FromForm] UpdateCaseDetailsRequest request)
        {
            return await _mediator.Send(new UpdateCaseDetailsCommand(request));
        }

        /// <summary>
        /// Creates a new case with its details and attachments.
        /// </summary>
        /// <param name="request">The case data including attachments.</param>
        /// <returns>Returns the created case identifier.</returns>
        [HttpPost("insert-case-details")]
        public async Task<Result<InsertCaseDetailsResponse>> InsertCaseDetails([FromForm] InsertCaseDetailsRequest request)
        {
            return await _mediator.Send(new InsertCaseDetailsCommand(request));
        }

        /// <summary>
        /// Creates a new case with its details, team, and referral in a single operation.
        /// </summary>
        [HttpPost("create-full-case")]
        public async Task<Result<CreateFullCaseResponse>> CreateFullCase([FromForm] CreateFullCaseRequest request)
        {
            return await _mediator.Send(new CreateFullCaseCommand(request));
        }

        /// <summary>
        /// Triggers execution stage processing for a specified case.
        /// </summary>
        /// <param name="request">The execution case request payload.</param>
        /// <returns>Execution stage result details.</returns>
        [HttpPut("ExecutionCase")]
        public async Task<Result<ExecutionCaseResponse>> ExecutionCase([FromBody] ExecutionCaseRequest request)
        {
            return await _mediator.Send(new ExecutionCaseCommand(request));
        }

        /// <summary>
        /// Updates the case secret level after validating user permission 
        /// and ensuring the new level is not lower than the current one.
        /// </summary>
        /// <param name="request">Case id and new secret level.</param>
        /// <returns>Returns the updated CaseId.</returns>
        [HttpPut("EditCaseSecretLevel")]
        public async Task<Result<EditCaseSecretLevelResponse>> EditCaseSecretLevel([FromBody] EditCaseSecretLevelRequest request)
        {
            return await _mediator.Send(new EditCaseSecretLevelCommand(request));
        }

        /// <summary>
        /// Updates the case weight after validating user permission.
        /// </summary>
        /// <param name="request">Case id and new weight.</param>
        /// <returns>Returns the updated CaseId.</returns>
        [HttpPut("EditCaseWeight")]
        public async Task<Result<EditCaseWeightResponse>> EditCaseWeight([FromBody] EditCaseWeightRequest request)
        {
            return await _mediator.Send(new EditCaseWeightCommand(request));
        }

        /// <summary>
        /// Processes referral of a case report.
        /// </summary>
        /// <param name="request">The referral request details.</param>
        /// <returns>Referral execution result.</returns>
        [HttpPut("ReferralCase")]
        public async Task<Result<ReferralCaseResponse>> ReferralSessionReport([FromForm] ReferralCaseRequest request)
        {
            return await _mediator.Send(new ReferralCaseCommand(request));
        }

        /// <summary>
        /// Returns a referred case back to previous stage/assignee.
        /// </summary>
        /// <param name="request">The return case request details.</param>
        /// <returns>Return execution result.</returns>
        [HttpPut("ReturnCase")]
        public async Task<Result<ReturnCaseResponse>> ReturnSessionReport([FromForm] ReturnCaseRequest request)
        {
            return await _mediator.Send(new ReturnCaseCommand(request));
        }

        /// <summary>
        /// Archives a case after completion or closing.
        /// </summary>
        /// <param name="request">The archive request payload.</param>
        /// <returns>Archive action result.</returns>
        [HttpPut("ArchiveCase")]
        public async Task<Result<ArchiveCaseResponse>> ArchiveCase([FromForm] ArchiveCaseRequest request)
        {
            return await _mediator.Send(new ArchiveCaseCommand(request));
        }

        /// <summary>
        /// Test endpoint for archiving a case.
        /// </summary>
        /// <param name="request">The test archive request.</param>
        /// <returns>Test archive action result.</returns>
        [HttpPut("ArchiveCaseTest")]
        public async Task<Result<ArchiveCaseTestResponse>> ArchiveCaseTest([FromQuery] ArchiveCaseTestRequest request)
        {
            return await _mediator.Send(new ArchiveCaseTestCommand(request));
        }

        /// <summary>
        /// Checks if execution team already exists for a case.
        /// </summary>
        /// <param name="request">The request payload containing case id.</param>
        /// <returns>Boolean indicating execution team existence.</returns>
        [HttpGet("IsTeamExecutionExist")]
        public async Task<Result<IsTeamExecutionExistResponse>> IsTeamExecutionExist([FromQuery] IsTeamExecutionExistRequest request)
        {
            return await _mediator.Send(new IsTeamExecutionExistQuery(request));
        }

        /// <summary>
        /// Updates judgment details for a case.
        /// </summary>
        /// <param name="request">Judgment update payload and documents.</param>
        /// <returns>Update judgment result.</returns>
        [HttpPut("UpdateJudgment")]
        public async Task<Result<UpdateJudgmentResponse>> UpdateJudgment([FromForm] UpdateJudgmentRequest request)
        {
            return await _mediator.Send(new UpdateJudgmentCommand(request));
        }

        /// <summary>
        /// Adds a general note to a case.
        /// </summary>
        /// <param name="request">The note content and case identifier.</param>
        /// <returns>Result containing added note details.</returns>
        [HttpPost("AddCaseGeneralNote")]
        public async Task<Result<AddCaseGeneralNoteResponse>> AddCaseGeneralNote([FromBody] AddCaseGeneralNoteRequest request)
        {
            return await _mediator.Send(new AddCaseGeneralNoteCommand(request));
        }

        /// <summary>
        /// Retrieves all general notes associated with a specific case.
        /// </summary>
        /// <param name="request">The case identifier query payload.</param>
        /// <returns>List of general notes for the case.</returns>
        [HttpGet("GetAllCaseGeneralNotesByCaseId")]
        public async Task<Result<GetAllCaseGeneralNotesByCaseIdResponse>> GetAllCaseGeneralNotesByCaseId([FromQuery] GetAllCaseGeneralNotesByCaseIdRequest request)
        {
            return await _mediator.Send(new GetAllCaseGeneralNotesByCaseIdQuery(request));
        }

        /// <summary>
        /// Deletes a general note from a case by note identifier.
        /// </summary>
        /// <param name="request">The delete request containing note identifier.</param>
        /// <returns>Delete execution result.</returns>
        [HttpDelete("DeleteCaseGeneralNote")]
        public async Task<Result<DeleteCaseGeneralNoteResponse>> DeleteCaseGeneralNote([FromQuery] DeleteCaseGeneralNoteRequest request)
        {
            return await _mediator.Send(new DeleteCaseGeneralNoteCommand(request));
        }

        /// <summary>
        /// Edits an existing general note of a case.
        /// </summary>
        /// <param name="request">The note payload with updated text and note id.</param>
        /// <returns>Edit execution result.</returns>
        [HttpPut("EditCaseGeneralNote")]
        public async Task<Result<EditCaseGeneralNoteResponse>> EditCaseGeneralNote([FromBody] EditCaseGeneralNoteRequest request)
        {
            return await _mediator.Send(new EditCaseGeneralNoteCommand(request));
        }

        /// <summary>
        /// Retrieves a single general note by its unique identifier.
        /// </summary>
        /// <param name="request">The request payload containing note id.</param>
        /// <returns>General note details.</returns>
        [HttpGet("GetCaseGeneralNoteById")]
        public async Task<Result<GetCaseGeneralNoteByIdResponse>> GetCaseGeneralNoteById([FromQuery] GetCaseGeneralNoteByIdRequest request)
        {
            return await _mediator.Send(new GetCaseGeneralNoteByIdQuery(request));
        }

        /// <summary>
        /// Updates lawsuit specific details for a case.
        /// </summary>
        /// <param name="request">Lawsuit details request payload.</param>
        /// <returns>Lawsuit details update result.</returns>
        [HttpPut("UpdateLawsuitDetails")]
        public async Task<Result<UpdateCaseLawsuitDetailsResponse>> UpdateLawsuitDetails([FromForm] UpdateCaseLawsuitDetailsRequest request)
        {
            return await _mediator.Send(new UpdateCaseLawsuitDetailsCommand(request));
        }

        /// <summary>
        /// Executes dynamic case search and filter query.
        /// </summary>
        /// <param name="query">Dynamic query filters and criteria.</param>
        /// <returns>Dynamic case search results.</returns>
        [HttpGet("DynamicCase")]
        public async Task<Result<DynamicCaseDto>> DynamicCaseQuery([FromQuery] DynamicCaseQuery query)
        {
            return await _mediator.Send(query);
        }

        /// <summary>
        /// Retrieves the lawsuit file details (document path and file information) associated with a specific case.
        /// </summary>
        /// <param name="caseId">The unique identifier of the case.</param>
        /// <returns>Returns the lawsuit file information for the specified case.</returns>
        [HttpGet("GetLawsuitFileByCaseId")]
        public async Task<Result<GetLawsuitFileByCaseIdResponse>> GetLawsuitFileByCaseId([FromQuery] Guid caseId)
        {
            return await _mediator.Send(new GetLawsuitFileByCaseIdQuery(caseId));
        }
        [HttpGet("GetReferralToUser")]
        public async Task<Result<GetReferralToUserResponse>> GetReferralToUser([FromQuery] GetReferralToUserRequest request)
        {
            return await _mediator.Send(new GetReferralToUserQuery(request));
        }


        [HttpPost("send-test-notification")]
        public async Task<IActionResult> SendTestNotification([FromQuery] Guid receiverUserId)
        {
            var senderId = LoggedInUserProvider.GetLoggedInUserId(HttpContext.RequestServices
                .GetRequiredService<IHttpContextAccessor>());

            var dto = new NotificationsDTO
            {
            
                ActionType = ActionType.AddNewCase,          // عدّله لأي قيمة موجودة في الـ enum عندك
                CaseId = Guid.NewGuid(),                     // لو CaseId عندك مش Guid بدّل النوع
                TeamMemberType = default,                    // أو أي قيمة مناسبة
                Receivers = new List<string> { receiverUserId.ToString() },
                DynamicFields = new List<DynamicFields>
        {
            new DynamicFields { FieldTitle = "OrderNumber", FieldValue = "12345" },
            new DynamicFields { FieldTitle = "OrderDay",    FieldValue = "Today" }
        }
            };

            await _notificationClient.SendDynamicNotifications(dto, senderId);

            // الإرسال بيحصل في الـ background، فالـ response هنا معناه إنه اتحط في الـ queue بس
            return Ok(new { Message = "Notification queued" });
        }
    }
}
