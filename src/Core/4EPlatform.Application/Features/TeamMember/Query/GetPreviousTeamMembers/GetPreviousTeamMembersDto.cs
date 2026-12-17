using System;
using System.Collections.Generic;
namespace _4EPlatform.Application.Features.TeamMember.Query.GetPreviousTeamMembers
{
    public class GetPreviousTeamMembersDto
    {
        public int CaseWeight { get; set; }
        public List<CasePreviousTeamMembersDto> TeamMembers { get; set; }
    }
    public class CasePreviousTeamMembersDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; }
        public string? Image { get; set; }
        public string? Email { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }
        public StageTeamMemberType StageTeamMemberType { get; set; }
        public Guid LKSecertLevelId { get; set; }
        public string SecertLevelNameAr { get; set; }
        public string SecertLevelNameEn { get; set; }
        public int AssigneeWeight { get; set; }
        public int? MemberWeights { get; set; }
        public int? PreviousExperience { get; set; }
        public bool IsRepresntor { get; set; }
        public bool IsActive { get; set; }
        public List<PreviousTeamMembersPremissionsDto> memberPremissions { get; set; } = new List<PreviousTeamMembersPremissionsDto>();
        public List<PreviousTeamMembersVacationDto> Vacations { get; set; } = new List<PreviousTeamMembersVacationDto>();
    }
    public class PreviousTeamMembersPremissionsDto
    {
        public Guid actionPermissionId { get; set; }
    }
    public class PreviousTeamMembersVacationDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Title { get; set; }
    }
}
