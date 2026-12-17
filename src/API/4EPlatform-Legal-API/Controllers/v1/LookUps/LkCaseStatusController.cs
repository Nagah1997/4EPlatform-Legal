using _4EPlatform.Application.Features.LookUps.LkCaseStatuses.Query.GetAll;
using _4EPlatform_studies_API.Controllers;

namespace _4EPlatform_Legal_API.Controllers.v1.LookUps
{
    /// <summary>
    /// API Controller for retrieving legal case status lookup records.
    /// </summary>
    public class LkCaseStatusController : BaseController
    {
        private IMediator _mediator;

        public LkCaseStatusController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all case statuses used when registering a case,
        /// such as Requested, In Review, and other statuses.
        /// </summary>
        /// 
        /// <param name="requestdto"></param>
        /// 

        [HttpGet("GetLkCaseStatus")]
        public async Task<Result<GetLK_LkCaseStatusResponse>> GetLkCaseStatus([FromQuery] GetAllLkCaseStatusRequest requestdto)
        {
            return await _mediator.Send(new GetLkCaseStatusQuery(requestdto));
        }
    
    }
}
