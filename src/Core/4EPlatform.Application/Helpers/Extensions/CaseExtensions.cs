using _4EPlatform.Application.Features.CaseFeatures.Query.Dto;

namespace _4EPlatform.Application.Helpers.Extensions
{
    public static class CaseExtensions
    {
        public static IQueryable<CaseDetailsDto> ToCaseDetailsDto(this IQueryable<Case> cases)
        {
            var caseDetailsDtos = cases.Select(c => new CaseDetailsDto
            {
                Id = c.Id,
                Code = c.CaseStages.OrderByDescending(cs => cs.CreatedOn).FirstOrDefault(a => a.CaseStageStatus == CaseStageStatus.Inprogress) != null ?
                       c.CaseStages.OrderByDescending(cs => cs.CreatedOn).FirstOrDefault(a => a.CaseStageStatus == CaseStageStatus.Inprogress).CaseNumber :

                         c.CaseStages.OrderByDescending(cs => cs.CreatedOn).FirstOrDefault() != null ?
                         c.CaseStages.OrderByDescending(cs => cs.CreatedOn).FirstOrDefault().CaseNumber : c.Code,

                TracsactionNumber = c.TracsactionNumber,
                TransactionId = c.TransactionId,
                SummaryOfTheLawsuit = c.SummaryOfTheLawsuit,
                LawsuitDescription = c.LawsuitDescription,
                LKSecertLevelId = c.LKSecertLevelId,
                LawsuitDate = c.LawsuitDate,
                Judgment = c.Judgment,
                CaseStatus = c.CaseStatus,
                Attribution = c.Attribution,

                // Related lookup DTOs
                LKLawsuitType = c.LKLawsuitType != null ? new LawsuitTypeDto
                {
                    Id = c.LKLawsuitType.Id,
                    NameAr = c.LKLawsuitType.NameAr,
                    NameEn = c.LKLawsuitType.NameEn
                } : null,

                LKCourtType = c.LKCourtType != null ? new CourtTypeDto
                {
                    Id = c.LKCourtType.Id,
                    NameAr = c.LKCourtType.NameAr,
                    NameEn = c.LKCourtType.NameEn
                } : null,

                LKCaseDirection = c.LKCourtType != null && c.LKCourtType.LKCaseDirection != null ? new CaseDirectionDto
                {
                    CaseDirectionId = c.LKCourtType.LKCaseDirection.Id,
                    CaseDirectionAr = c.LKCourtType.LKCaseDirection.NameAr,
                    CaseDirectionEn = c.LKCourtType.LKCaseDirection.NameEn
                } : null,
                // Related collection DTOs
                CaseStage = c.CaseStages
                .Where(cs => cs.CaseStageStatus == CaseStageStatus.Inprogress)
                .OrderByDescending(cs => cs.Index).Select(cs => new CaseStageDto
                {
                    Id = cs.Id,
                    LKPleadingStage = cs.LKPleadingStage != null ? new PleadingStageDto
                    {
                        Id = cs.LKPleadingStage.Id,
                        NameAr = cs.LKPleadingStage.NameAr,
                        NameEn = cs.LKPleadingStage.NameEn
                    } : null,
                    CaseStatus = cs.LkCaseStatus != null ? new LkCaseStatusDto
                    {
                        Id = cs.LkCaseStatus.Id,
                        NameAr = cs.LkCaseStatus.NameAr,
                        NameEn = cs.LkCaseStatus.NameEn
                    } : null,
                    ExectionDocument = cs.ExectionDocument,
                    JudgmentNumber = cs.JudgmentNumber,
                    FilePath = cs.FilePath,
                    FileName = cs.FileName,
                }).FirstOrDefault(),

                AttachmentCases = c.AttachmentCases
                .Where(a => a.IsAttachmentMain == true)
                .Select(a => new AttachmentCaseDto
                {
                    Id = a.Id,
                    FileName = a.FileName,
                    Name = a.Name,
                    FileUrl = a.FileUrl,
                    Description = a.Description,
                    Note = a.Note,
                    CaseAttachmentType = a.CaseAttachmentType,
                    IsAttachmentMain = a.IsAttachmentMain,
                    UrlType = a.UrlType,
                    LkSecretLevelId = a.LkSecretLevelId,
                    LkAttachmentTypeId = a.LkAttachmentTypeId
                }).ToList(),

                CaseReferrals = c.CaseReferrals.Select(cr => new CaseReferralDto
                {
                    Id = cr.Id,
                    UserId = cr.UserId,
                    TeamMemberType = cr.TeamMemberType,
                    Note = cr.Note,
                    MemberAction = cr.MemberAction,
                    CreatedBy = cr.CreatedBy,
                    CreatedOn = cr.CreatedOn,
                    FreomTeammemberType = cr.FreomTeammemberType
                }).ToList(),

                LawsuitRequests = c.LawsuitRequests.Select(lr => new LawsuitRequestDto
                {
                    Id = lr.Id,
                    Description = lr.Description
                }).ToList(),

                CaseCategories = c.CaseCategories.Select(cc => new CaseCategoryDto
                {
                    CategoryId = cc.CategoryId
                }).ToList(),

                CaseRelations = c.CaseRelations.Select(cr => new CaseRelationDto
                {
                    Id = cr.Id,
                    RelatedReferenceId = cr.RelatedReferenceId,
                    CaseRelationReference = cr.CaseRelationReference
                }).ToList(),

                CaseOpeningKeys = c.CaseOpeningKeys.Select(cok => new CaseOpeningKeyDto
                {
                    OpeningKeys = new List<CaseOpeningKeyItemDto>
                    {
                        new CaseOpeningKeyItemDto
                        {
                            Id = cok.OpeningKeyId
                        }
                    }
                }).ToList()

            }).AsQueryable();

            return caseDetailsDtos;
        }
    }
}