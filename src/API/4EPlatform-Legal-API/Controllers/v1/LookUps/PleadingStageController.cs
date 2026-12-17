using _4EPlatform.Application.Features.LookUps.LkCaseStatuses.Query.GetAll;
using _4EPlatform.Application.Features.LookUps.PleadingStages.Query.GetAllByCaseStage;
using _4EPlatform.Application.Features.pleadingFeatures.Query.GetPetitionStages;
using _4EPlatform_studies_API.Controllers;

namespace _4EPlatform_Legal_API.Controllers.v1.LookUps
{
    /// <summary>
    /// API Controller for retrieving pleading stage lookup definitions and types.
    /// </summary>
    public class PleadingStageController : BaseController
    {
        private IMediator _mediator;

        public PleadingStageController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all stages of the case status that have been recorded.
        /// </summary>
        /// <param name="requestdto"></param>   

        [HttpGet("GetPleadingStatus")]
        public async Task<Result<GetPleadingStageResponse>> GetPleadingStatus([FromQuery] GetAllPleadingStageRequest requestdto)
        {
            return await _mediator.Send(new GetPleadingStageQuery(requestdto));
        }

        /// <summary>
        /// Retrieves a PleadingStage by its type with related LKCaseStatus details.
        /// </summary>
        /// <remarks>
        /// Allowed PleadingType values:
        /// - **8** = Petition 
        /// - **17** = RequesToChangetheRuling 
        /// - **18** = RequestForInterpretationOftheRuling 
        /// </remarks>
       [HttpGet("GetPleadingStageByType")]
        public async Task<Result<GetPetitionStagesResponse>> GetPleadingStageByType([FromQuery] GetPetitionStagesRequest dto)
        {
            return await _mediator.Send(new GetPetitionStagesQuery(dto));
        }
    }
}
