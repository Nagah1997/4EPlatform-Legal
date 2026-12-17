namespace _4EPlatform.Application.Features.CaseFeatures.Query.Dto
{
    public class CaseDetailsDto
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string? TracsactionNumber { get; set; }
        public string? SummaryOfTheLawsuit { get; set; }
        public string? LawsuitDescription { get; set; }
        public string? Attribution { get; set; }
        public Guid? LKSecertLevelId { get; set; }
        public string? SecretLevelNameAr { get; set; }
        public string? SecretLevelNameEn { get; set; }
        public Guid? TransactionId {  get; set; }
        public DateTime? LawsuitDate { get; set; }
        public string? Judgment { get; set; }
        public CaseStatus CaseStatus { get; set; }
        public CaseStageDto? CaseStage { get; set; }

        // Related lookup DTOs
        public LawsuitTypeDto? LKLawsuitType { get; set; }
        public CourtTypeDto? LKCourtType { get; set; }
        public CaseDirectionDto? LKCaseDirection { get; set; }

        // Related collection DTOs
        public ICollection<AttachmentCaseDto> AttachmentCases { get; set; } = [];
        public ICollection<CaseReferralDto> CaseReferrals { get; set; } = [];
        public ICollection<LawsuitRequestDto> LawsuitRequests { get; set; } = [];
        public ICollection<CaseCategoryDto> CaseCategories { get; set; } = [];
        public ICollection<CaseRelationDto> CaseRelations { get; set; } = [];
        public ICollection<CaseOpeningKeyDto> CaseOpeningKeys { get; set; } = [];
    }
}