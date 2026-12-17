namespace _4EPlatform.Application.Features.TeamMember.Query.GetAllByTeamMemberTypeWithDetails
{
    public class GetAllByTeamMemberTypeWithDetailsDto
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; }
        public string Image { get; set; }
        public string? Email { get; set; }
        public TeamMemberType TeamMemberType { get; set; }
        public Guid LKSecertLevelId { get; set; }
        public string SecertLevelNameAr { get; set; }
        public string SecertLevelNameEn { get; set; }
        public int AssigneeWeight { get; set; }
        public int? MemberWeights { get; set; }
        public int? PreviousExperience { get; set; }
        public List<TeamMemberTypeWithDetailsVacationDto> Vacations { get; set; } = new List<TeamMemberTypeWithDetailsVacationDto>();
    }
    public class TeamMemberTypeWithDetailsVacationDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Title { get; set; }
    }
}
