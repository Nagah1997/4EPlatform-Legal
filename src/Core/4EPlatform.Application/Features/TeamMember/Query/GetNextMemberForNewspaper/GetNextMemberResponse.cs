using _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId;
using _4EPlatForm.Infrastrucure.Pagination;
using System.Collections.Generic;

namespace _4EPlatform.Application.Features.TeamMember.Query.GetNextMemberForNewspaper
{
    public class GetNextMemberResponse
    {
        public List<GetTeamMemberByCaseIdDto>? NextMembers { get; set; }
    }
}
