namespace _4EPlatform.Application.Features.TeamMember.Command.ProcessAndCreateTeam
{
    public class ProcessAndCreateTeamCommand : IRequest<Result<ProcessAndCreateTeamResponse>>
    {
        public ProcessAndCreateTeamCommand(ProcessAndCreateTeamRequest dto)
        {
            Dto = dto;
        }

        public ProcessAndCreateTeamRequest Dto { get; set; }
    }
}
