using _4EPlatform.Application.Features.CaseFeature.Command.UpdateCasePerson;
using _4EPlatform.Application.Features.CaseFeature.Query.GetCasePerson;
using _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCaseDetails;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseDetailsForTeamProcessing;
using _4EPlatform.Application.Features.Referral.Command.Referral;
using _4EPlatform.Application.Features.Referral.DTO;
using _4EPlatform.Application.Features.Referral.Query.GetAllReferralNotes;

namespace _4EPlatform_Legal_API.Controllers.v1
{
    /// <summary>
    /// API Controller for managing legal team formation, case details review, team assignments, and supervisor referrals.
    /// </summary>
    public class LegalTeamFormationController : BaseController
    {
        private readonly IMediator _mediator;

        public LegalTeamFormationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves case details required during legal team formation processing.
        /// </summary>
        /// <param name="request">Request containing case id.</param>
        /// <returns>Case details for team formation.</returns>
        [HttpGet("GetCaseDetailsForTeamFormation")]
        public async Task<Result<GetCaseDetailsForTeamProcessingResponse>> GetCaseDetailsForTeamFormation([FromQuery] GetCaseDetailsForTeamProcessingRequest request)
        {
            return await _mediator.Send(new GetCaseDetailsForTeamProcessingQuery(request));
        }

        /// <summary>
        /// Edits case details during legal team formation.
        /// </summary>
        /// <param name="request">Updated case details request.</param>
        /// <returns>Update result.</returns>
        [HttpPut("EditCaseDetails")]
        public async Task<Result<UpdateCaseDetailsResponse>> EditCaseDetails([FromForm] UpdateCaseDetailsRequest request)
        {
            return await _mediator.Send(new UpdateCaseDetailsCommand(request));
        }

        /// <summary>
        /// Retrieves case persons attached to a case for legal team formation.
        /// </summary>
        /// <param name="dto">Request containing case id.</param>
        /// <returns>Case person information.</returns>
        [HttpGet("GetCasePerson")]
        public async Task<Result<GetCasePersonResponse>> CreateLegalTeamFormation([FromQuery] GetCasePersonRequest dto)
        {
            return await _mediator.Send(new GetCasePersonQuery(dto));
        }

        /// <summary>
        /// Updates case persons assigned during legal team formation.
        /// </summary>
        /// <param name="dto">Update case person request.</param>
        /// <returns>Update result.</returns>
        [HttpPut("UpdateCasePerson")]
        public async Task<Result<UpdateCasePersonResponse>> UpdateLegalTeamFormation([FromBody] UpdateCasePersonRequest dto)
        {
            return await _mediator.Send(new UpdateCasePersonCommand(dto));
        }

        /// <summary>
        /// Creates a referral from a supervisor or legal secretry.
        /// </summary>
        /// <param name="dto">The data transfer object containing referral details.</param>
        /// <returns>A result containing the response of the referral creation operation.</returns>
        [HttpPut("AddReferralFromSupervisorOrlegalSecretry")]
        public async Task<Result<AddReferralFromSupervisorOrlegalSecretryResponse>> AddReferralFromSupervisorOrlegalSecretry([FromForm] AddReferralFromSupervisorToStudyDTO dto)
        {
            return await _mediator.Send(new AddReferralFromSupervisorOrlegalSecretryCommand(dto));
        }

        /// <summary>
        /// Retrieves additional files and referral notes based on the specified criteria.
        /// </summary>
        /// <param name="dto">The criteria for retrieving additional files and referral notes.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the additional files and
        /// referral notes response.</returns>

        [HttpGet("GetAdditionalFilesAndReferralNotes")]
        public async Task<Result<GetAdditionalFilesAndReferralNotesResponse>> GetAdditionalFilesAndReferralNotes([FromQuery] GetAllReferralNotesDTO dto)
        {
            return await _mediator.Send(new GetAdditionalFilesAndReferralNotesQuery(dto));
        }
    }
}
