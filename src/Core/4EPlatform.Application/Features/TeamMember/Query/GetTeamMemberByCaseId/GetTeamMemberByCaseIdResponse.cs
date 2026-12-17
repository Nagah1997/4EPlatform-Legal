using _4EPlatForm.Infrastrucure.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId
{
    public class GetTeamMemberByCaseIdResponse : ResponsePagination
    {
        public List<GetTeamMemberByCaseIdDto> Dto { get; set; }
    }
}
