using _4EPlatform.Application.Features.CaseCompleteStage.Command.Update;
using _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.NotObjection;
using _4EPlatform.Application.Features.CaseStage.Query.GetCompleteStage;
using _4EPlatform.Application.Features.CaseStageFeaure.Command.AddClaimForPerformance;
using _4EPlatform.Application.Features.CaseStageFeaure.Command.AddJudgementFile;
using _4EPlatform.Application.Features.CaseStageFeaure.Command.AddReferralFromCaseStage;
using _4EPlatform.Application.Features.CaseStageFeaure.Command.DeleteCaseSatge;
using _4EPlatform.Application.Features.CaseStageFeaure.Command.EndRegulatoryDurtion;
using _4EPlatform.Application.Features.CaseStageFeaure.Command.PreparationOfPetitionNewspaper;
using _4EPlatform.Application.Features.CaseStageFeaure.Command.UpdateJudgementFile;
using _4EPlatform.Application.Features.CaseStageFeaure.DTO.AddReferralFromCaseStageDTOS;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByCaseId;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByNewsPaperIds;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCasePath;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseIdForHiostry;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByNewsPaperIds;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageDetailsForTeamFormation;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetJudgementFileById;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetRepresentiveCaseSageByCaseId;
using _4EPlatform.Application.Features.Masharakat.Query.GetCaseStagesForShare;
namespace _4EPlatform_Legal_API.Controllers.v1.CaseStage
{

    /// <summary>
    /// API Controller for managing case workflow stages, timeline history, judgment files, and stage completion statuses.
    /// </summary>
    public class CaseStageController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Retrieves the workflow path of a specific case.
        /// </summary>
        /// <param name="caseId">The unique identifier of the case.</param>
        /// <returns>
        /// Returns the ordered list of case stages with their status and metadata.
        /// </returns>
        [HttpGet("CasePath/{caseId}")]
        public async Task<Result<GetCasePathResponse>> GetCasePath(Guid caseId)
        {
            return await _mediator.Send(new GetCasePathQuery(caseId));
        }

        /// <summary>
        /// Retrieves all case stages associated with a specific case.
        /// </summary>
        /// <param name="dto">The query request containing case id and optional filters.</param>
        /// <returns>A result containing a list of case stages with related details.</returns>
        [HttpGet("GetCaseStageByCaseId")]
        public async Task<Result<GetCaseStageByCaseIdResponse>> GetCaseStageByCaseId([FromQuery] GetCaseStageByCaseIdRequest dto)
        {
            return await _mediator.Send(new GetCaseStageByCaseIdQuery(dto));
        }

        /// <summary>
        /// Retrieves case stage history log for a specific case id.
        /// </summary>
        /// <param name="dto">The history query request.</param>
        /// <returns>Stage history log result.</returns>
        [HttpGet("GetCaseStageByCaseIdForHiostry")]
        public async Task<Result<GetCaseStageByCaseIdForHiostryResponse>> GetCaseStageByCaseIdForHiostry([FromQuery] GetCaseStageByCaseIdForHiostryRequest dto)
        {
            return await _mediator.Send(new GetCaseStageByCaseIdForHiostryQuery(dto));
        }

        /// <summary>
        /// Retrieves all case stages for a specific case, pre-filtered by specified newspaper IDs.
        /// </summary>
        /// <param name="dto">Contains CaseId, optional IsExecution flag, and the list of NewsPaperIds to include.</param>
        /// <returns>Same stage structure as GetCaseStageByCaseId, with newspapers pre-filtered.</returns>
        [HttpPost("GetCaseStageByNewsPaperIds")]
        public async Task<Result<GetCaseStageByNewsPaperIdsResponse>> GetCaseStageByNewsPaperIds(
            [FromBody] GetCaseStageByNewsPaperIdsRequest dto)
        {
            return await _mediator.Send(new GetCaseStageByNewsPaperIdsQuery(dto));
        }

        /// <summary>
        /// Retrieves representative case stage by parent stage id.
        /// </summary>
        /// <param name="dto">The parent stage request payload.</param>
        /// <returns>Representative stage response.</returns>
        [HttpGet("GetRepresentiveCaseSageParentCaseStageId")]
        public async Task<Result<GetRepresentiveCaseSageByParentCaseStageIdResponse>> GetRepresentiveCaseSageParentCaseStageId([FromQuery] GetRepresentiveCaseSageByParentCaseStageIdRequest dto)
        {
            return await _mediator.Send(new GetRepresentiveCaseSageByParentCaseStageIdQuery(dto));
        }

        /// <summary>
        /// Retrieves case stages available for external sharing.
        /// </summary>
        /// <param name="dto">The share request query.</param>
        /// <returns>Case stage share details.</returns>
        [HttpGet("GetCaseStagesForShare")]
        public async Task<Result<GetCaseStagesForShareResponse>> GetCaseStagesForShare([FromQuery] GetCaseStagesForShareRequest dto)
        {
            return await _mediator.Send(new GetCaseStagesForShareQuery(dto));
        }

        /// <summary>
        /// Retrieves case stage details for legal team formation.
        /// </summary>
        /// <param name="dto">Request containing stage id.</param>
        /// <returns>Stage details for team assignment.</returns>
        [HttpGet("GetCaseStageDetailsForTeamFormation")]
        public async Task<Result<GetCaseStageDetailsForTeamFormationResponse>> GetCaseStageDetailsForTeamFormation([FromQuery] GetCaseStageDetailsForTeamFormationRequest dto)
        {
            return await _mediator.Send(new GetCaseStageDetailsForTeamFormationQuery(dto));
        }

        /// <summary>
        /// Deletes a case stage based on the specified request data.
        /// </summary>
        /// <param name="requst">The request object containing the details of the case stage to delete.</param>
        /// <returns>A result containing the outcome of the delete operation.</returns>
        [HttpDelete("DeleteCaseStage")]
        public async Task<Result<DeleteCaseStageResponse>> DeleteCaseSatge([FromBody] DeleteCaseStageRequest requst)
        {
            return await _mediator.Send(new DeleteCaseStageCommand(requst));
        }

        /// <summary>
        /// Attaches a judgment file to a case stage.
        /// </summary>
        /// <param name="request">Judgment file payload.</param>
        /// <returns>Result containing created judgment file entry.</returns>
        [HttpPost("AddJudgementFile")]
        public async Task<Result<AddJudgementFileResponse>> AddJudgementFile([FromForm] AddJudgementFileRequest request)
        {
            return await _mediator.Send(new AddJudgementFileCommand(request));
        }

        /// <summary>
        /// Updates an existing judgment file attachment.
        /// </summary>
        /// <param name="request">Updated judgment file request.</param>
        /// <returns>Update result.</returns>
        [HttpPut("UpdateJudgementFile")]
        public async Task<Result<UpdateJudgementFileResponse>> UpdateJudgementFile([FromForm] UpdateJudgementFileRequest request)
        {
            return await _mediator.Send(new UpdateJudgementFileCommand(request));
        }

        /// <summary>
        /// Retrieves all judgment files associated with a case id.
        /// </summary>
        /// <param name="request">Query containing case id.</param>
        /// <returns>List of judgment files.</returns>
        [HttpGet("GetAllJudgementFileByCaseId")]
        public async Task<Result<GetAllJudgementFileByCaseIdResponse>> GetAllJudgementFileByCaseId([FromQuery] GetAllJudgementFileByCaseIdRequest request)
        {
            return await _mediator.Send(new GetAllJudgementFileByCaseIdQuery(request));
        }

        /// <summary>
        /// Retrieves judgment files filtered by newspaper ids.
        /// </summary>
        /// <param name="request">Request payload containing newspaper ids list.</param>
        /// <returns>List of judgment files.</returns>
        [HttpPost("GetAllJudgementFileByNewsPaperIds")]
        public async Task<Result<GetAllJudgementFileByCaseIdResponse>> GetAllJudgementFileByNewsPaperIds([FromBody] GetAllJudgementFileByNewsPaperIdsRequest request)
        {
            return await _mediator.Send(new GetAllJudgementFileByNewsPaperIdsQuery(request));
        }

        /// <summary>
        /// Retrieves a single judgment file entry by id.
        /// </summary>
        /// <param name="request">Request containing judgment file id.</param>
        /// <returns>Judgment file details.</returns>
        [HttpGet("GetJudgementFileById")]
        public async Task<Result<GetJudgementFileByIdResponse>> GetJudgementFileById([FromQuery] GetJudgementFileByIdRequest request)
        {
            return await _mediator.Send(new GetJudgementFileByIdQuery(request));
        }

        /// <summary>
        /// Retrieves completion stage details for a case and pleading stage.
        /// </summary>
        /// <param name="caseId">Unique case identifier.</param>
        /// <param name="pleadingStageId">Unique pleading stage identifier.</param>
        /// <returns>Completion stage response.</returns>
        [HttpGet("{caseId}/{pleadingStageId}")]
        public async Task<Result<GetCompleteStageResponse>> GetCompleteStage(Guid caseId, Guid pleadingStageId)
        {
            var query = new GetCompleteStageQuery(caseId, pleadingStageId);
            return await _mediator.Send(query);
        }

        /// <summary>
        /// Updates completion stage status.
        /// </summary>
        /// <param name="dto">Completion stage update payload.</param>
        /// <returns>Update completion stage response.</returns>
        [HttpPut("UpdateComplationStage")]
        public async Task<Result<UpdateComplationStageResponse>> UpdateComplationStage([FromBody] UpdateComplationStageRequest dto)
        {
            return await _mediator.Send(new UpdateComplationStageCommand(dto));
        }

        /// <summary>
        /// Creates a new performance-claim case stage and its related newspaper for the specified case.
        /// </summary>
        /// <param name="request">The input payload containing case, template, and optional newspaper content data.</param>
        /// <returns>The identifiers of the created case stage and case newspaper.</returns>
        [HttpPost("AddClaimForPerformance")]
        public async Task<Result<AddClaimForPerformanceResponse>> AddClaimForPerformance([FromForm] AddClaimForPerformanceRequest request)
        {
            return await _mediator.Send(new AddClaimForPerformanceCommand(request));
        }

        /// <summary>
        /// Creates a new petition-preparation stage from an existing case stage and adds a linked newspaper.
        /// </summary>
        /// <param name="request">The input payload containing source case stage, pleading/status identifiers, template, and optional content.</param>
        /// <returns>The identifiers of the created case stage and case newspaper.</returns>
        [HttpPost("PreparationOfPetitionNewspaper")]
        public async Task<Result<PreparationOfPetitionNewspaperResponse>> PreparationOfPetitionNewspaper([FromBody] PreparationOfPetitionNewspaperRequest request)
        {
            return await _mediator.Send(new PreparationOfPetitionNewspaperCommand(request));
        }

        /// <summary>
        /// Adds a referral from a case stage.
        /// </summary>
        /// <param name="dto">The input payload containing the referral data.</param>
        /// <returns>The identifier of the created referral.</returns>
        [HttpPut("AddReferralFromCaseStage")]
        public async Task<Result<AddReferralFromCaseStageResponse>> AddReferralFromCaseStage([FromForm] AddReferralFromCaseStageDTO dto)
        {
            return await _mediator.Send(new AddReferralFromCaseStageCommand(dto));
        }

        /// <summary>
        /// Marks a case stage as finished.
        /// </summary>
        /// <param name="request">Finish stage request payload.</param>
        /// <returns>Finish stage result.</returns>
        [HttpPut("FinishCaseStage")]
        public async Task<Result<FinishCaseStageReponse>> FinishCaseStage([FromBody] FinishCaseStageRequest request)
        {
            return await _mediator.Send(new FinishCaseStageCommand(request));
        }

        /// <summary>
        /// Ends regulatory duration period for a case stage.
        /// </summary>
        /// <param name="request">Regulatory duration end request payload.</param>
        /// <returns>Regulatory duration end response.</returns>
        [HttpPut("EndRegulatoryDurtion")]
        public async Task<Result<EndRegulatoryDurtionResponse>> EndRegulatoryDurtion([FromBody] EndRegulatoryDurtionRequest request)
        {
            return await _mediator.Send(new EndRegulatoryDurtionCommand(request));
        }
    }
}







