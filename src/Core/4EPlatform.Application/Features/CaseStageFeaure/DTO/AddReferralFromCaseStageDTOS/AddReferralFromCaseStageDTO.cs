namespace _4EPlatform.Application.Features.CaseStageFeaure.DTO.AddReferralFromCaseStageDTOS
{
    public class AddReferralFromCaseStageDTO
    {
        public Guid CaseStageID { get; set; }
        public Guid CaseID { get; set; }

        public List<AddAdditionalAttachmentFromCaseStageDTO> AdditionalAttachment { get; set; } = new();
        public List<AddReferralNoteFromCaseStageDTO> ReferralNotes { get; set; } = new();
    }
}
