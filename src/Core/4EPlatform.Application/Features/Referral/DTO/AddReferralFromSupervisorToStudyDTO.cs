namespace _4EPlatform.Application.Features.Referral.DTO
{
    public class AddReferralFromSupervisorToStudyDTO
    {
        public Guid CaseId { get; set; }

        public List<AddAdditionalAttachmentDTO> postAdditionalAttachmentDTOs { get; set; } = new();
        public List<AddReferralNoteDTO> postReferralNoteDTOs { get; set; } = new();
    }
}
