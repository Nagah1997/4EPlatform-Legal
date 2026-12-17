namespace _4EPlatform.Application.Features.TeamMember.Command.AddNewParticipant
{
    /// <summary>
    /// Command to add new participants to an existing legal case team.
    /// Validates that the user has authorization and ensures proper indexing of new participants.
    /// </summary>
    public class AddNewParticipantCommand : IRequest<Result<AddNewParticipantResponse>>
    {
        /// <summary>
        /// Initializes a new instance of the AddNewParticipantCommand class.
        /// </summary>
        /// <param name="caseId">The unique identifier of the case</param>
        /// <param name="request">Request containing the new participants to add</param>
        public AddNewParticipantCommand(Guid caseId, AddNewParticipantRequest request)
        {
            CaseId = caseId;
            Request = request;
        }

        /// <summary>
        /// Gets or sets the unique identifier of the case.
        /// </summary>
        public Guid CaseId { get; set; }
        
        /// <summary>
        /// Gets or sets the request containing the new participants to add.
        /// </summary>
        public AddNewParticipantRequest Request { get; set; } 
    }
  
}
