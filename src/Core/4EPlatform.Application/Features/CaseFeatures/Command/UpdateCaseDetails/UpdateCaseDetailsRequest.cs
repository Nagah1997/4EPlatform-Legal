namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCaseDetails
{
    public class UpdateCaseDetailsRequest
    {
        public Guid CaseId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? SummaryOfTheLawsuit { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? LawsuitDescription { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Attribution { get; set; }          
        public Guid? LKSecertLevelId { get; set; }        
        public Guid? LKLawsuitTypeId { get; set; }
        public Guid? LKCourtId { get; set; }
        public DateTime LawsuitDate { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Judgment { get; set; }
        public UpdateCaseStageRequest CaseStage { get; set; }

        // Collections
        public List<UpdateLawsuitRequestRequest>? LawsuitRequests { get; set; } 
        public List<UpdateCaseRelationRequest>? CaseRelations { get; set; }
        public List<UpdateAttachmentCaseRequest>? AttachmentCases { get; set; }
        public List<Guid>? CaseCategories { get; set; }
        public List<Guid>? CaseOpeningKeys { get; set; }
        public List<Guid>? DeletedAttachmentIds { get; set; }
        [PreventInjection]
        public string? Code { get; set; }
    }

    public class UpdateCaseStageRequest
    {
        public Guid Id { get; set; }
        public Guid LKPleadingStageId { get; set; }
        public Guid CaseStatusId { get; set; }
        public ExectionDocument? ExectionDocument { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? JudgementNumber { get; set; }
        public IFormFile? Attachment { get; set; }


    }

    public class UpdateLawsuitRequestRequest
    {
        [PreventInjection(allowNewLines: true)]
        public string? Description { get; set; }
    }

    public class UpdateAttachmentCaseRequest
    {
        public Guid? Id { get; set; }
        public Guid? LkSecretLevelId { get; set; }
    }

    public class UpdateCaseRelationRequest
    {
        public string? RelatedReferenceId { get; set; }
        public CaseRelationReference CaseRelationReference { get; set; }
    }

    public class SeCertLevelUpdateRequest
    {
        public Guid Id { get; set; }
        public int Index { get; set; }

    }
}
