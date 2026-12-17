using _4EPlatform.Application.Features.LookUps.LkCaseStatuses.Query.GetAll;
using _4EPlatform.Application.Features.RelatedCases.Query.GetAll;

namespace _4EPlatform_Legal_API.Controllers.v1.RealtedCases
{
    /// <summary>
    /// API Controller for searching and querying related legal cases.
    /// </summary>
    public class RealtedCasesController : BaseController
    {
        private IMediator _mediator;

        public RealtedCasesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all cases related to the case currently being registered.
        /// Note: Only returns archived cases where the logged-in user is a member of the case team
        /// and has the required secret level permission.
        /// </summary>
        /// <param name="requestdto"></param>

        [HttpGet("GetRealtedCasetatus")]
        public async Task<Result<GetRealtedCaseResponse>> GetRealtedCasetatus([FromQuery] GetAllRealtedCaseRequest requestdto)
        {
            return await _mediator.Send(new GetRealtedCaseQuery(requestdto));
        }
    
    
    }
}
