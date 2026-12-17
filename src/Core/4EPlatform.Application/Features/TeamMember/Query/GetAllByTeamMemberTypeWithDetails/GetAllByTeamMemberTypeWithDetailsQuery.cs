namespace _4EPlatform.Application.Features.TeamMember.Query.GetAllByTeamMemberTypeWithDetails
{
    public class GetAllByTeamMemberTypeWithDetailsQuery : IRequest<Result<GetAllByTeamMemberTypeWithDetailsResponse>>
    {
        public TeamMemberType TeamMemberType { get; set; }
        [PreventInjection]
        public string? Search { get; set; }
        public int PageNumber { get; set; } 
        public int PageSize { get; set; } 
        public Guid? CaseId { get; set; }
    }
}
