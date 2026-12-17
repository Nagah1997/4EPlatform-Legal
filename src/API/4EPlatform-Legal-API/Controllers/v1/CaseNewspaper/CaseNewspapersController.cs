using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddAppealNewspaperForBOG;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddDefense;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddFinalReport;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForBOG;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForRival;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddMemo;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaper;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaperForRival;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddProcedure;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateCourtResponse;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperComments;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperCommentsForShare;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperPreviosVersion;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePassingRefferal;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePublicReferral;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePublicReferralForShare;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.DepositeCaseNewsPaper;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.ReturnCaseNewsPaper;
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Comment;
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.CreateCourtResponse;
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.GetAllNewspaperperCaseDashboard;
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetAllNewspaperperCaseDashboard;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetCaseNewsPapersForWithdraw;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByCaseId;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByNewsPaperIds;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperById;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperComments;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperDefence;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperRefferal;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.IsAuthorizeToWithdrawParper;
using _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.DeleteMemo;
using _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.EndOfThePeriodForExchangingMemo;
using _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.PassingCaseNewsPaperByCertified;
using _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.PassingCaseNewsPaperByParticipant;
using _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.PassingCaseNewsPaperByStudy;
using _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.UpdateNewsPaperTemplate;
using _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.WithdrawCaseNewsPaper;
using _4EPlatform.Application.Features.CaseNewsPaperFeature.Query.GetDepartmentData;
using _4EPlatform.Application.Features.CaseStageFeaure.Command.AddCaseStageFromSecrter;
using _4EPlatform.Application.Features.CaseStageFeaure.DTO;
using _4EPlatform.Application.Features.NewsPaper.Command.AcceptPaper;
using _4EPlatform.Application.Features.NewsPaper.Command.CompletionPaper;
using _4EPlatform.Application.Features.NewsPaper.Command.RejectPaper;
using _4EPlatform.Application.Features.NewsPaper.Query.GetRivalNewsPapers;

namespace _4EPlatform_Legal_API.Controllers.v1.CaseNewspaper
{

    /// <summary>
    /// API Controller for managing case newspapers, memos, defenses, court responses, and workflow approvals.
    /// </summary>
    public class CaseNewspapersController : BaseController
    {
        private readonly IMediator _mediator;

        public CaseNewspapersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Adds a new case newspaper entry with attachments.
        /// </summary>
        /// <param name="request">The request payload for adding a newspaper.</param>
        /// <returns>A result containing added newspaper details.</returns>
        [HttpPost("AddNewspaper")]
        public async Task<Result<AddNewspaperResponse>> AddNewCaseNewspaper([FromForm] AddNewspaperRequest request)
        {
            return await _mediator.Send(new AddCaseNewspaperCommand(request));
        }

        /// <summary>
        /// Adds a newspaper submitted by the rival party.
        /// </summary>
        /// <param name="request">The rival newspaper request payload.</param>
        /// <returns>Added rival newspaper result.</returns>
        [HttpPost("AddNewspaperForRival")]
        public async Task<Result<AddNewspaperForRivalResponse>> AddNewspaperForRival([FromForm] AddNewspaperForRivalRequest request)
        {
            return await _mediator.Send(new AddNewspaperForRivalCommand(request));
        }

        /// <summary>
        /// Adds a new legal memorandum (memo) to a case stage session.
        /// </summary>
        /// <param name="request">The memo request details and attached file.</param>
        /// <returns>Added memo result.</returns>
        [HttpPost("AddMemo")]
        public async Task<Result<AddMemoResponse>> AddNewMemo([FromForm] AddMemoRequest request)
        {
            return await _mediator.Send(new AddMemoCommand(request));
        }

        /// <summary>
        /// Adds a high court newspaper for the rival party.
        /// </summary>
        /// <param name="request">The request payload.</param>
        /// <returns>Added high newspaper result.</returns>
        [HttpPost("AddHighNewspaperForRival")]
        public async Task<Result<AddHighNewspaperForRivalResponse>> AddHighNewspaperForRival([FromForm] AddHighNewspaperForRivalRequest request)
        {
            return await _mediator.Send(new AddHighNewspaperForRivalCommand(request));
        }

        /// <summary>
        /// Adds a high court newspaper for BOG.
        /// </summary>
        /// <param name="request">The request details.</param>
        /// <returns>Added newspaper response.</returns>
        [HttpPost("AddHighNewspaperForBOG")]
        public async Task<Result<AddHighNewspaperForBOGResponse>> AddHighNewspaperForBOG([FromForm] AddHighNewspaperForBOGRequest request)
        {
            return await _mediator.Send(new AddHighNewspaperForBOGCommand(request));
        }

        /// <summary>
        /// Adds an appeal newspaper for BOG.
        /// </summary>
        /// <param name="request">The appeal newspaper request details.</param>
        /// <returns>Added appeal newspaper response.</returns>
        [HttpPost("AddAppealNewspaperForBOG")]
        public async Task<Result<AddAppealNewspaperForBOGResponse>> AddAppealNewspaperForBOG([FromForm] AddAppealNewspaperForBOGRequest request)
        {
            return await _mediator.Send(new AddAppealNewspaperForBOGCommand(request));
        }

        /// <summary>
        /// Adds a new legal defense document entry.
        /// </summary>
        /// <param name="request">Defense document payload.</param>
        /// <returns>Added defense result.</returns>
        [HttpPost("AddDefense")]
        public async Task<Result<AddDefenseResponse>> AddNewDefense([FromForm] AddDefenseRequest request)
        {
            return await _mediator.Send(new AddDefneseCommand(request));
        }

        /// <summary>
        /// Adds a procedural action document to a case newspaper.
        /// </summary>
        /// <param name="request">Procedure request payload.</param>
        /// <returns>Added procedure response.</returns>
        [HttpPost("AddProcedure")]
        public async Task<Result<AddProcedureResponse>> AddProcedure([FromForm] AddProcedureRequest request)
        {
            return await _mediator.Send(new AddProcedureCommand(request));
        }

        /// <summary>
        /// Passes a specific Case Newspaper to a Participant for review.
        /// </summary>
        [HttpPost("passing-by-study/{caseId}")]
        public async Task<Result<PassingCaseNewsPaperByStudyResponse>> PassingCaseNewsPaperByStudy([FromRoute] Guid caseId, [FromForm] PassingCaseNewsPaperByStudyRequest request)
        {
            var result = await _mediator.Send(new PassingCaseNewsPaperByStudyCommand(caseId, request));
            return result;
        }

        /// <summary>
        /// Passes a Case Newspaper from a Participant to the next Participant or to Legal Certified for approval.
        /// </summary>
        [HttpPost("passing-by-participant/{caseId}")]
        public async Task<Result<PassingCaseNewsPaperByParticipantResponse>> PassingCaseNewsPaperByParticipant([FromRoute] Guid caseId, [FromForm] PassingCaseNewsPaperByParticipantRequest request)
        {
            var result = await _mediator.Send(new PassingCaseNewsPaperByParticipantCommand(caseId, request));
            return result;
        }

        /// <summary>
        /// Passes a Case Newspaper from Legal Certified to the Legal Representative and finishes the newspaper flow.
        /// </summary>
        [HttpPost("passing-by-certified/{caseId}")]
        public async Task<Result<PassingCaseNewsPaperByCertifiedResponse>> PassingCaseNewsPaperByCertified([FromRoute] Guid caseId, [FromForm] PassingCaseNewsPaperByCertifiedRequest request)
        {
            var result = await _mediator.Send(new PassingCaseNewsPaperByCertifiedCommand(caseId, request));
            return result;
        }

        /// <summary>
        /// Returns a Case Newspaper back to a specific team member.
        /// </summary>
        [HttpPost("return-CaseNewsPaper/{caseId}")]
        public async Task<Result<ReturnCaseNewsPaperResponse>> ReturnCaseNewsPaper([FromRoute] Guid caseId, [FromBody] ReturnCaseNewsPaperRequest request)
        {
            var result = await _mediator.Send(new ReturnCaseNewsPaperCommand(caseId, request));
            return result;
        }

        /// <summary>
        /// Allows a user to withdraw a Case Newspaper they previously passed, provided it hasn't been moved further.
        /// </summary>
        [HttpPost("withdraw/{caseId}")]
        public async Task<Result<WithdrawCaseNewsPaperResponse>> WithdrawCaseNewsPaper([FromRoute] Guid caseId, [FromBody] WithdrawCaseNewsPaperRequest request)
        {
            var result = await _mediator.Send(new WithdrawCaseNewsPaperCommand(caseId, request));
            return result;
        }

        /// <summary>
        /// Updates the content template of a case newspaper.
        /// </summary>
        /// <param name="CaseNewsPaperId">The newspaper unique identifier.</param>
        /// <param name="dto">The updated template content request.</param>
        /// <returns>Update result.</returns>
        [HttpPut("UpdateNewsPaperTemplate/{CaseNewsPaperId}")]
        public async Task<Result<UpdateNewsPaperTemplateResponse>> UpdateNewsPaperTemplate(Guid CaseNewsPaperId, UpdateNewsPaperTemplateRequest dto)
        {
            return await _mediator.Send(new UpdateNewsPaperTemplateCommand(CaseNewsPaperId, dto));
        }

        /// <summary>
        /// Retrieves referrals associated with a case newspaper.
        /// </summary>
        /// <param name="request">Request parameters for newspaper referrals.</param>
        /// <returns>Newspaper referral details.</returns>
        [HttpGet("GetNewsPaperRefferal")]
        public async Task<Result<GetNewsPaperRefferalResponse>> GetNewsPaperRefferal([FromQuery] RequestNewsPaperRefferalDto request)
        {
            return await _mediator.Send(new GetNewsPaperRefferalQuery(request));
        }

        /// <summary>
        /// Retrieves defense details for a specific newspaper.
        /// </summary>
        /// <param name="request">The defense request payload.</param>
        /// <returns>Newspaper defense information.</returns>
        [HttpGet("GetNewsPaperDefence")]
        public async Task<Result<GetNewsPaperDefenceResponse>> GetNewsPaperDefence([FromQuery] GetNewsPaperDefenceRequest request)
        {
            return await _mediator.Send(new GetNewsPaperDefenceQuery(request));
        }

        /// <summary>
        /// Retrieves comments associated with a case newspaper.
        /// </summary>
        /// <param name="request">Comment query filters.</param>
        /// <returns>List of newspaper comments.</returns>
        [HttpGet("GetNewsPaperComments")]
        public async Task<Result<GetNewsPaperCommentsResponse>> GetNewsPaperComments([FromQuery] GetNewsPaperCommentRequestDto request)
        {
            return await _mediator.Send(new GetNewsPaperCommentsQuery(request));
        }

        /// <summary>
        /// Retrieves detailed information for a specific newspaper by id.
        /// </summary>
        /// <param name="request">The request payload with newspaper id.</param>
        /// <returns>Newspaper details result.</returns>
        [HttpGet("GetNewsPaperById")]
        public async Task<Result<GetNewsPaperByIdResponse>> GetNewsPaperById([FromQuery] GetNewsPaperByIdRequest request)
        {
            return await _mediator.Send(new GetNewsPaperByIdQuery(request));
        }

        /// <summary>
        /// Creates a public referral for a case newspaper.
        /// </summary>
        /// <param name="request">Public referral request payload.</param>
        /// <returns>Created public referral result.</returns>
        [HttpPost("CreatePublicReferral")]
        public async Task<Result<CreatePublicReferralResponse>> CreatePublicReferral([FromBody] CreatePublicReferralRequest request)
        {
            return await _mediator.Send(new CreatePublicReferralCommand(request));
        }

        /// <summary>
        /// Creates a shared public referral for a case newspaper.
        /// </summary>
        /// <param name="request">Shared public referral request payload.</param>
        /// <returns>Created public referral result.</returns>
        [HttpPost("CreatePublicReferralForShare")]
        public async Task<Result<CreatePublicReferralResponse>> CreatePublicReferralForShare([FromBody] CreatePublicReferralRequest request)
        {
            return await _mediator.Send(new CreatePublicReferralForShareCommand(request));
        }

        /// <summary>
        /// Creates a passing referral for a case newspaper.
        /// </summary>
        /// <param name="request">Passing referral request payload.</param>
        /// <returns>Created passing referral result.</returns>
        [HttpPost("CreatePassingRefferal")]
        public async Task<Result<CreatePassingRefferalResponse>> CreatePassingRefferal([FromBody] CreatePassingRefferalRequest request)
        {
            return await _mediator.Send(new CreatePassingRefferalCommand(request));
        }

        /// <summary>
        /// Archives current state and creates a previous version entry for a newspaper.
        /// </summary>
        /// <param name="request">The request payload containing previous version data.</param>
        /// <returns>Previous version creation result.</returns>
        [HttpPost("CreateNewsPaperPreviosVersion")]
        public async Task<Result<CreateNewsPaperPreviosVersionResponse>> CreateNewsPaperPreviosVersion([FromBody] CreateNewsPaperPreviosVersionRequest request)
        {
            return await _mediator.Send(new CreateNewsPaperPreviosVersionCommand(request));
        }

        /// <summary>
        /// Adds comments to a case newspaper.
        /// </summary>
        /// <param name="request">Comment creation payload.</param>
        /// <returns>Comment creation result.</returns>
        [HttpPost("CreateNewsPaperComments")]
        public async Task<Result<CreateNewsPaperCommentsResponse>> CreateNewsPaperComments([FromBody] CreateNewsPaperCommentsRequest request)
        {
            return await _mediator.Send(new CreateNewsPaperCommentsCommand(request));
        }

        /// <summary>
        /// Adds shared comments to a case newspaper.
        /// </summary>
        /// <param name="request">Shared comment creation payload.</param>
        /// <returns>Comment creation result.</returns>
        [HttpPost("CreateNewsPaperCommentsForShare")]
        public async Task<Result<CreateNewsPaperCommentsResponse>> CreateNewsPaperCommentsForShare([FromBody] CreateNewsPaperCommentsRequest request)
        {
            return await _mediator.Send(new CreateNewsPaperCommentsForShareCommand(request));
        }

        /// <summary>
        /// Accepts a submitted newspaper.
        /// </summary>
        /// <param name="Dto">Accept paper request DTO.</param>
        /// <returns>Accept result response.</returns>
        [HttpPut("AcceptPaper")]
        public async Task<Result<AcceptPaperResponse>> AcceptPaper(AcceptPaperRequest Dto)
        {
            return await _mediator.Send(new AcceptPaperCommand { Request = Dto });
        }

        /// <summary>
        /// Rejects a submitted newspaper by id.
        /// </summary>
        /// <param name="PaperId">The id of the newspaper to reject.</param>
        /// <returns>Reject paper result.</returns>
        [HttpPut("RejectPaper/{PaperId}")]
        public async Task<Result<RejectPaperResponse>> RejectPaper(Guid PaperId)
        {
            return await _mediator.Send(new RejectPaperCommand { NewPaperId = PaperId });
        }

        /// <summary>
        /// Marks paper as completed.
        /// </summary>
        /// <param name="Dto">Completion request payload.</param>
        /// <returns>Completion result.</returns>
        [HttpPut("CompletionPaper")]
        public async Task<Result<CompletionPaperResponse>> CompletionPaper([FromForm] CompletionPaperRequest Dto)
        {
            return await _mediator.Send(new CompletionPaperCommand { Request = Dto });
        }

        /// <summary>
        /// Submits a final report for a case newspaper.
        /// </summary>
        /// <param name="request">The final report payload and file.</param>
        /// <returns>Added final report response.</returns>
        [HttpPost("AddFinalReport")]
        public async Task<Result<AddFinalReportResponse>> AddFinalReport([FromForm] AddFinalReportRequest request)
        {
            return await _mediator.Send(new AddFinalReportCommand(request));
        }

        /// <summary>
        /// Retrieves final reports for a specific case id.
        /// </summary>
        /// <param name="request">Query payload containing case id.</param>
        /// <returns>Final report details.</returns>
        [HttpGet("GetFinalReportsByCaseId")]
        public async Task<Result<GetFinalReportsByCaseIdResponse>> GetFinalReportsByCaseId([FromQuery] GetFinalReportsByCaseIdRequest request)
        {
            return await _mediator.Send(new GetFinalReportsByCaseIdQuery(request));
        }

        /// <summary>
        /// Retrieves final reports for specified newspaper ids.
        /// </summary>
        /// <param name="request">Request containing newspaper ids list.</param>
        /// <returns>Final reports result.</returns>
        [HttpPost("GetFinalReportsByNewsPaperIds")]
        public async Task<Result<GetFinalReportsByCaseIdResponse>> GetFinalReportsByNewsPaperIds([FromBody] GetFinalReportsByNewsPaperIdsRequest request)
        {
            return await _mediator.Send(new GetFinalReportsByNewsPaperIdsQuery(request));
        }

        /// <summary>
        /// Deposits a case newspaper into official legal record.
        /// </summary>
        /// <param name="NewspaperId">Unique newspaper id.</param>
        /// <returns>Deposit operation result.</returns>
        [HttpPut("Deposit/{NewspaperId}")]
        public async Task<Result<DepositCaseNewsPaperResponse>> Deposit([FromRoute] Guid NewspaperId)
        {
            return await _mediator.Send(new DepositCaseNewsPaperCommand(new DepositCaseNewsPaperRequest { NewspaperId = NewspaperId }));
        }

        /// <summary>
        /// Creates court response for a case newspaper.
        /// </summary>
        /// <param name="request">Court response request data.</param>
        /// <returns>Created court response details.</returns>
        [HttpPost("CreateCourtResponse")]
        public async Task<Result<CreateCourtResponseRsponse>> CreateCourtResponse([FromForm] CreateCourtResponseRequestDto request)
        {
            return await _mediator.Send(new CreateCourtResponseCommand(request));
        }

        /// <summary>
        /// Retrieves rival newspapers for a specific case stage where SourceType is not BOG.
        /// Used when adding a reply group to select which rival newspapers to reply to.
        /// </summary>
        /// <param name="dto">Contains the CaseStageId to filter newspapers.</param>
        /// <returns>Paginated list of rival newspapers with their pleading stage details.</returns>
        [HttpGet("GetRivalNewsPapers")]
        public async Task<Result<GetRivalNewsPapersResponse>> GetRivalNewsPapers([FromQuery] GetRivalNewsPapersRequest dto)
        {
            return await _mediator.Send(new GetRivalNewsPapersQuery(dto));
        }

        /// <summary>
        /// Retrieves newspapers eligible for withdrawal by case id.
        /// </summary>
        /// <param name="caseId">Unique case identifier.</param>
        /// <returns>List of newspapers that can be withdrawn.</returns>
        [HttpGet("GetCaseNewsPapersForWithdraw/{caseId}")]
        public async Task<Result<GetCaseNewsPapersForWithdrawResponse>> GetCaseNewsPapersForWithdraw([FromRoute] Guid caseId)
        {
            return await _mediator.Send(new GetCaseNewsPapersForWithdrawQuery(caseId));
        }

        /// <summary>
        /// Adds a new case stage by a legal secretary.
        /// Validates the request, sends it to the application layer, and returns the operation result.
        /// </summary>
        /// <param name="request">The request data containing case stage details, pleading information, and optional attachment.</param>
        /// <returns>A result containing the add case stage response and operation status.</returns>
        [HttpPost("AddCaseStageFromSecrter")]
        public async Task<Result<AddCaseStageFromSecrterResponse>> AddCaseStageFromSecrter([FromForm] AddCaseStageFromSecrterDTO request)
        {
            return await _mediator.Send(new AddCaseStageFromSecrterCommand(request));
        }

        /// <summary>
        /// Retrieves dashboard listing of all newspapers for a case.
        /// </summary>
        /// <param name="dto">Dashboard query request payload.</param>
        /// <returns>Paginated dashboard newspaper data.</returns>
        [HttpGet("GetAllNewspaperperCaseDashboard")]
        public async Task<Result<GetAllNewspaperperCaseDashboardResponse>> GetAllNewspaperperCaseDashboard([FromQuery] GetAllNewspaperperCaseDashboardRequestDto dto)
        {
            return await _mediator.Send(new GetAllNewspaperperCaseDashboardQuery(dto));
        }

        /// <summary>
        /// Ends the period for exchanging memorandums for the specified case stage and session.
        /// </summary>
        /// <param name="Dto">
        /// Contains the case stage and session information required to end the memorandum exchange period.
        /// </param>
        /// <returns>
        /// A result containing the updated case and case stage identifiers.
        /// </returns>
        [HttpPut("EndOfThePeriodForExchangingMemo")]
        public async Task<Result<EndOfThePeriodForExchangingMemoResponse>> EndOfThePeriodForExchangingMemo([FromQuery] EndOfThePeriodForExchangingMemoRequest Dto)
        {
            return await _mediator.Send(new EndOfThePeriodForExchangingMemoCommand(Dto));
        }

        /// <summary>
        /// Checks if the logged-in user is authorized to withdraw a specific newspaper.
        /// </summary>
        /// <param name="dto">The request containing newspaper id.</param>
        /// <returns>Authorization check status.</returns>
        [HttpGet("IsAuthorizeToWithdrawParper")]
        public async Task<Result<IsAuthorizeToWithdrawParperResponse>> IsAuthorizeToWithdrawParper([FromQuery] IsAuthorizeToWithdrawParperRequest dto)
        {
            return await _mediator.Send(new IsAuthorizeToWithdrawParperQuery(dto));
        }

        /// <summary>
        /// Deletes a memo with the specified identifier.
        /// </summary>
        /// <param name="request">The request containing the identifier of the memo to delete.</param>
        /// <returns>A result containing the outcome of the delete operation.</returns>
        [HttpDelete("DeleteMemo")]
        public async Task<Result<DeleteMemoResponse>> DeleteMemo([FromForm] DeleteMemoRequest request)
        {
            var response = await _mediator.Send(new DeleteMemoCommand
            {
                Id = request.Id,
            });

            return response;
        }

        /// <summary>
        /// Retrieves department data based on the specified query and returns the result asynchronously.
        /// </summary>
        /// <param name="request">The query containing parameters for retrieving department data.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the department data retrieval.</returns>
        [HttpGet("GetDepartmentData")]
        public async Task<Result<GetDepartmentDataResponse>> GetDepartmentData([FromQuery] GetDepartmentDataRequest request)
        {
            return await _mediator.Send(new GetDepartmentDataQuery(request));
        }
    }
}

