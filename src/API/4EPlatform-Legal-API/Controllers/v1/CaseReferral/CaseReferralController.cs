using _4EPlatform.Application.Features.Referral.Command.CreateReferralNote;
using _4EPlatform.Application.Features.Referral.Query.GetReferralNotes;

namespace _4EPlatform_Legal_API.Controllers.v1.CaseReferral
{
    /// <summary>
    /// API Controller for managing referral communications and referral notes on legal cases.
    /// </summary>
    public class CaseReferralController : BaseController
    {
        private readonly IMediator _mediator;

        public CaseReferralController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all referral notes associated with a specific case.
        /// It provides the communication history (referrals) made on the specified case.
        /// </summary>
        /// <param name="caseId">The unique identifier of the case.</param>
        /// <returns>
        /// A result containing a list of referral notes with the sender, receiver details, and note content.
        /// </returns>
        /// <exception cref="UnauthorizedAccessException">
        /// Thrown if the logged-in user doesn't have the appropriate permissions to access this case's data.
        /// </exception>
        [HttpGet("GetAllReferralNotes/{caseId}")]
        public async Task<Result<GetReferralNotesResponse>> GetAllReferralNotes(Guid caseId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var request = new GetReferralNotesRequest { CaseId = caseId, PageNumber = pageNumber, PageSize = pageSize };
            return await _mediator.Send(new GetReferralNotesQuery(request));
        }



        /// <summary>
        /// Creates a new referral note for a specific case.
        /// It allows a team member to add a communication note related to the case.
        /// </summary>
        /// <param name="request">
        /// The request containing the case identifier, note content, 
        /// and the optional team member type to which the referral is directed.
        /// </param>
        /// <returns>
        /// A result containing the identifier of the newly created referral note.
        /// </returns>
        /// <exception cref="UnauthorizedAccessException">
        /// Thrown if the logged-in user is not authorized to add a referral note to this case.
        /// </exception>
        [HttpPost("AddReferralNote")]
        public async Task<Result<CreateReferralNoteResponse>> CreateReferralNotes([FromBody] CreateReferralNoteRequest request)
        {
            return await _mediator.Send(new CreateReferralNoteCommand(request));
        }

    }
}
