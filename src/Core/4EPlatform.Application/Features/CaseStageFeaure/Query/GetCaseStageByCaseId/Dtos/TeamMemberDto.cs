using _4EPlatform.Domain.Models.CaseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos
{ 
    public class TeamMemberDto
    {
        public Guid Id { get; set; }
        public int Index { get; set; }
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public string? imgUrl { get; set; }
        public string? ExternalUserName { get; set; }
        public StageTeamMemberType StageTeamMemberType { get; set; } // المشاركة فريق العمل في الترافع او التنفيذ
        public int MemberWeight { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }
        public CaseMemberProgress CaseMemberProgress { get; set; }
        public bool IsRepresntor { get; set; } = false; // البديل
        public Guid CaseId { get; set; }
        public bool IsActive { get; set; }
        public TeamMemberChangeType teamMemberChangeType { get; set; }
        public VacationProtoDto? vacationDtos { get; set; }

    }
}
