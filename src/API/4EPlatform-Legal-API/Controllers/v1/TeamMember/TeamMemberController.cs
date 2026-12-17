using _4EPlatform.Application.Features.TeamMember.Command.ActiveTeamMember;
using _4EPlatform.Application.Features.TeamMember.Command.AddNewParticipant;
using _4EPlatform.Application.Features.TeamMember.Command.CancelActiveTeamMember;
using _4EPlatform.Application.Features.TeamMember.Command.ChangeTeamMember;
using _4EPlatform.Application.Features.TeamMember.Command.ProcessAndCreateTeam;
using _4EPlatform.Application.Features.TeamMember.Command.UpdateWeightTeamMember;
using _4EPlatform.Application.Features.TeamMember.Query.GetAllByTeamMemberTypeWithDetails;
using _4EPlatform.Application.Features.TeamMember.Query.GetNextMemberForNewspaper;
using _4EPlatform.Application.Features.TeamMember.Query.GetPreviousTeamMembers;
using _4EPlatform.Application.Features.TeamMember.Query.GetReplacementTeamMembers;
using _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId;
using _4EPlatform.Application.Features.TeamMember.Query.GetTeamMembersForCaseProcess;
using _4EPlatform.Application.Features.TeamMember.Query.UpdateAndGetPreviousPleadingTeam;

namespace _4EPlatform_Legal_API.Controllers.v1.TeamMember
{
    /// <summary>
    /// Controller for managing team member operations in legal cases.
    /// Handles adding, changing, excluding team members, updating weights, and managing permissions.
    /// </summary>
    public class TeamMemberController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Retrieves the next available team members in the workflow sequence for a specific case newspaper.
        /// The sequence follows: Student -> Participant(s) -> Accreditor -> Representative.
        /// Logic accounts for whether the newspaper has been returned.
        /// </summary>
        /// <param name="query">Request containing the NewsPaperId</param>
        /// <returns>Result containing the list of potential next team members</returns>
        [HttpGet("GetNextMemberForNewspaper")]
        public async Task<Result<GetNextMemberResponse>> GetNextMemberForNewspaper([FromQuery] GetNextMemberRequest query)
        {
            return await _mediator.Send(new GetNextMemberQuery { requestdto = query });
        }
        /// <summary>
        /// Updates team members from Pleading stage to All and retrieves the updated team.
        /// </summary>
        /// <param name="query">Request containing the CaseId</param>
        /// <returns>Result containing the updated team members</returns>
        [HttpGet("GetAndUpdatePreviousPleadingTeam")]
        public async Task<Result<GetTeamMemberByCaseIdResponse>> GetAndUpdatePreviousPleadingTeam([FromQuery] UpdateAndGetPreviousPleadingTeamRequest query)
        {
            return await _mediator.Send(new UpdateAndGetPreviousPleadingTeamQuery(query));
        }
        /// <summary>
        /// Processes and creates a legal team for a case based on the provided team configuration.
        /// </summary>
        /// <param name="dto">The team configuration data including team members and their roles</param>
        /// <returns>Result containing the created team information</returns>
        [HttpPut("ProcessAndCreateTeam")]
        public async Task<Result<ProcessAndCreateTeamResponse>> ProcessAndCreateTeam([FromBody] ProcessAndCreateTeamRequest dto)
        {
            return await _mediator.Send(new ProcessAndCreateTeamCommand(dto));
        }

        /// <summary>
        /// Adds new participants to an existing legal case team.
        /// </summary>
        /// <param name="CaseId">The unique identifier of the case</param>
        /// <param name="request">Request containing the new participants to add</param>
        /// <returns>Result indicating success or failure of the operation</returns>
        [HttpPost("AddNewParticipant/{CaseId}")]
        public async Task<Result<AddNewParticipantResponse>> AddNewParticipant(Guid CaseId, [FromBody] AddNewParticipantRequest request)
        {
            var result = await _mediator.Send(new AddNewParticipantCommand(CaseId, request));
            return result;
        }

        /// <summary>
        /// Changes an existing team member to a new user while preserving permissions and role.
        /// </summary>
        /// <param name="CaseId">The unique identifier of the case</param>
        /// <param name="request">Request containing the old member ID and new user ID</param>
        /// <returns>Result indicating success or failure of the operation</returns>
        [HttpPut("ChangeTeamMember/{CaseId}")]
        public async Task<Result<ChangeTeamMemberResponse>> ChangeTeamMember(Guid CaseId, [FromBody] ChangeTeamMemberRquest request)
        {
            var result = await _mediator.Send(new ChangeTeamMemberCommand(CaseId, request));
            return result;
        }

        /// <summary>
        /// Excludes an active team member and activates their substitute representative.
        /// </summary>
        /// <param name="CaseId">The unique identifier of the case</param>
        /// <param name="rquset">Request containing the member to exclude and optional note</param>
        /// <returns>Result indicating success or failure of the operation</returns>
        [HttpPut("ActiveTeamMember/{CaseId}")]
        public async Task<Result<ActiveTeamMemberResponse>> ActiveTeamMember(Guid CaseId, [FromBody] ActiveTeamMemberRquset rquset)
        {
            var result = await _mediator.Send(new ActiveTeamMemberCommand(CaseId, rquset));
            return result;
        }


        /// <summary>   
        /// Cancels the active status of a team member and deactivates their substitute representative.
        /// </summary>
        /// <param name="CaseId">The unique identifier of the case</param>
        /// <param name="rquset">Request containing the member to cancel and optional note</param>
        /// <!--/ <returns>Result indicating success or failure of the operation</returns-->
        [HttpPut("CancelActiveTeamMember/{CaseId}")]
        public async Task<Result<CancelActiveTeamMemberResponse>> CancelActiveTeamMember(Guid CaseId, [FromBody] CancelActiveTeamMemberRequest rquset)
        {
            var result = await _mediator.Send(new CancelActiveTeamMemberCommand(CaseId, rquset));
            return result;

        }

        /// <summary>
        /// Updates the weight distribution for team members in a case.
        /// Total weight must not exceed 100%.
        /// </summary>
        /// <param name="CaseId">The unique identifier of the case</param>
        /// <param name="request">Request containing team member weights</param>
        /// <returns>Result indicating success or failure of the operation</returns>
        [HttpPut("UpdateWeightTeamMember/{CaseId}")]
        public async Task<Result<UpdateWeightTeamMemberResponse>> UpdateWeightTeamMember(Guid CaseId, [FromBody] UpdateWeightTeamMemberRequest request)
        {
            var result = await _mediator.Send(new UpdateWeightTeamMemberCommand(CaseId, request));
            return result;
        }

        /// <summary>
        /// Retrieves all team members associated with a specific case.
        /// </summary>
        /// <param name="requestdto">Request containing the case ID and pagination parameters</param>
        /// <returns>Result containing the list of team members for the case</returns>
        [HttpGet("GetTeamMemberByCaseId")]
        public async Task<Result<GetTeamMemberByCaseIdResponse>> GetTeamMemberByCaseId([FromQuery] GetTeamMemberByCaseIdRequest requestdto)
        {
            return await _mediator.Send(new GetTeamMemberByCaseIdQuery(requestdto));
        }


        /// <summary>
        /// Retrieves all team members for a specific case process,
        /// including their weights, roles, and active status,
        /// based on the current stage of the case.
        /// </summary>
        /// <param name="query">Query object containing the CaseId</param>
        /// <returns>
        /// Result containing the list of team members and case weight
        /// </returns>
        [HttpGet("GetTeamMembersForProcess")]
        public async Task<Result<GetTeamMembersForProcessResponse>> GetTeamMembersForProcess([FromQuery] GetTeamMembersForProcessQuery query)
        {
            return await _mediator.Send(query);
        }


        /// <summary>
        /// Retrieves all previous team members associated with a specific case,
        /// including their roles, assignments, and participation history.
        /// </summary>
        /// <param name="query">Query object containing the CaseId and optional filters</param>
        /// <returns>
        /// Result containing the list of previous team members and their details
        /// </returns>
        [HttpGet("GetPreviousTeamMembers")]
        public async Task<Result<GetPreviousTeamMembersResponse>> GetPreviousTeamMembers([FromQuery] GetPreviousTeamMembersQuery query)
        {
            return await _mediator.Send(query);
        }

        /// <summary>
        /// Retrieves all team members filtered by team member type.
        /// </summary>
        /// <param name="query">Query containing the team member type filter</param>
        /// <returns>Result containing the list of team members matching the type</returns>
        [HttpGet("GetAllByTeamMemberTypeWithDetails")]
        public async Task<Result<GetAllByTeamMemberTypeWithDetailsResponse>> GetAllByTeamMemberTypeWithDetails([FromQuery] GetAllByTeamMemberTypeWithDetailsQuery query)
        {
            try
            {
                return await _mediator.Send(query);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Returns a list of inactive team members who are eligible to replace
        /// the specified team member, based on their <see cref="StageTeamMemberType"/>.
        /// </summary>
        [HttpGet("replacement")]
        public async Task<Result<GetReplacementTeamMembersResponse>> GetReplacementMembers([FromQuery] GetReplacementTeamMembersQuery query, CancellationToken cancellationToken)
            => await _mediator.Send(query);
    }
}

