using _4EPlatform.Application.Features.CaseFeatures.Command.InsertCaseDetails;
using _4EPlatform.Application.Features.TeamMember.Command.ProcessAndCreateTeam;
using _4EPlatform.Application.Features.Referral.DTO;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.CreateFullCase
{
    public class CreateFullCaseRequest
    {
        public InsertCaseDetailsRequest CaseDetails { get; set; }
        public CreateTeamDetailsRequest TeamDetails { get; set; }
        public CreateReferralDetailsRequest ReferralDetails { get; set; }
    }

    // نسخ مخصصة للـ Create Full Case بدون الـ CaseId
    public class CreateTeamDetailsRequest
    {
        public int CaseWeight { get; set; }
        public virtual ICollection<CreateTeamMemberDto> TeamMembers { get; set; } = new HashSet<CreateTeamMemberDto>();
    }

    public class CreateReferralDetailsRequest
    {
        public List<AddAdditionalAttachmentDTO> postAdditionalAttachmentDTOs { get; set; } = new();
        public List<AddReferralNoteDTO> postReferralNoteDTOs { get; set; } = new();
    }
}
