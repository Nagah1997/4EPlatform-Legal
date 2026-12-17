namespace _4EPlatform.Application.Features.CaseStageFeaure.DTO.AddReferralFromCaseStageDTOS
{
    public class AddAdditionalAttachmentFromCaseStageDTO
    {
        public Guid? AttachmentId { get; set; }  // id of the attachment to be added

        public string? FileName { get; set; }   //
        [PreventInjection(allowNewLines: true)]
        public string? Name { get; set; }      //////
        public IFormFile? AttachmentFile { get; set; }  /////

        public Guid LkSecretLevelId { get; set; }  ///
        public Guid LkAttachmentTypeId { get; set; }  // نوع المستند/////
        [PreventInjection(allowNewLines: true)]
        public string? Description { get; set; }   ////
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }   ///


    }

}
