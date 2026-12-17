using System;
using System.Collections.Generic;

namespace _4EPlatform.Application.Features.CasePermissionFeature.Command.UpdateCasePermissionForTeamMember
{
    public class UpdateCasePermissionForTeamMemberRequest
    {
        public Guid CaseTeamMemberId { get; set; }
        public List<Guid> ActionPermissionIds { get; set; } = new List<Guid>();
    }
}
