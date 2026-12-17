using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCaseDetails
{
    public class UpdateCaseDetailsCommandValidator : AbstractValidator<UpdateCaseDetailsCommand>
    {
        public UpdateCaseDetailsCommandValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.Request)
                .NotNull().WithMessage(localizer["RequestBodyCannotBeNull"]);

            RuleFor(x => x.Request)
                .SetValidator(new UpdateCaseDetailsRequestValidator(localizer)!)
                .When(x => x.Request != null);
        }
    }

    public class UpdateCaseDetailsRequestValidator : AbstractValidator<UpdateCaseDetailsRequest>
    {
        public UpdateCaseDetailsRequestValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.CaseId)
                .NotEmpty().WithMessage(localizer["CaseIdRequired"]);

            RuleFor(x => x.SummaryOfTheLawsuit)
                .MaximumLength(500).WithMessage(localizer["SummaryMaxLength"])
                .When(x => !string.IsNullOrEmpty(x.SummaryOfTheLawsuit));

            RuleFor(x => x.LawsuitDescription)
                .MaximumLength(2000).WithMessage(localizer["LawsuitDescriptionMaxLength"])
                .When(x => !string.IsNullOrEmpty(x.LawsuitDescription));

            RuleFor(x => x.Attribution)
                .MaximumLength(500).WithMessage(localizer["AttributionMaxLength"])
                .When(x => !string.IsNullOrEmpty(x.Attribution));

            RuleFor(x => x.LKSecertLevelId)
                .NotEqual(Guid.Empty).WithMessage(localizer["InvalidSecretLevelId"])
                .When(x => x.LKSecertLevelId.HasValue);

            RuleFor(x => x.LKLawsuitTypeId)
                .NotEqual(Guid.Empty).WithMessage(localizer["InvalidLawsuitTypeId"])
                .When(x => x.LKLawsuitTypeId.HasValue);

            RuleFor(x => x.CaseStage)
                .NotNull().WithMessage(localizer["CaseStageRequired"]);

            RuleFor(x => x.CaseStage)
                .SetValidator(new UpdateCaseStageRequestValidator(localizer)!)
                .When(x => x.CaseStage != null);

            RuleForEach(x => x.LawsuitRequests)
                .SetValidator(new UpdateLawsuitRequestRequestValidator(localizer))
                .When(x => x.LawsuitRequests != null && x.LawsuitRequests.Any());

            RuleForEach(x => x.AttachmentCases)
                .SetValidator(new UpdateAttachmentCaseRequestValidator(localizer))
                .When(x => x.AttachmentCases != null && x.AttachmentCases.Any());

            RuleForEach(x => x.CaseRelations)
                .SetValidator(new UpdateCaseRelationRequestValidator(localizer))
                .When(x => x.CaseRelations != null && x.CaseRelations.Any());

            RuleFor(x => x.DeletedAttachmentIds)
                .Must(ids => ids!.All(id => id != Guid.Empty))
                .WithMessage(localizer["DeletedAttachmentIdsInvalid"])
                .When(x => x.DeletedAttachmentIds != null && x.DeletedAttachmentIds.Any());

            RuleFor(x => x.CaseCategories)
                .Must(categories => categories.All(c => c != Guid.Empty))
                .WithMessage(localizer["CaseCategoriesInvalid"])
                .When(x => x.CaseCategories != null && x.CaseCategories.Any());

            RuleFor(x => x.CaseOpeningKeys)
                .Must(keys => keys.All(k => k != Guid.Empty))
                .WithMessage(localizer["CaseOpeningKeysInvalid"])
                .When(x => x.CaseOpeningKeys != null && x.CaseOpeningKeys.Any());

            
        }
    }

    public class UpdateCaseStageRequestValidator : AbstractValidator<UpdateCaseStageRequest>
    {
        public UpdateCaseStageRequestValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(localizer["StageIdRequired"]);

            RuleFor(x => x.LKPleadingStageId)
                .NotEmpty().WithMessage(localizer["PleadingStageIdRequired"]);

            RuleFor(x => x.CaseStatusId)
                .NotEmpty().WithMessage(localizer["CaseStatusIdRequired"]);

            RuleFor(x => x.JudgementNumber)
                .NotEmpty().WithMessage(localizer["JudgementNumberRequired"])
                .When(x => x.ExectionDocument == ExectionDocument.Judgment);

            RuleFor(x => x.Attachment)
                .NotNull().WithMessage(localizer["AttachmentRequired"])
                .When(x => x.ExectionDocument == ExectionDocument.File);

            RuleFor(x => x)
                .SetValidator(new CaseAttatchmentRequestValidator(localizer)!)
                .When(x => x.Attachment != null);
        }
    }

    public class UpdateLawsuitRequestRequestValidator : AbstractValidator<UpdateLawsuitRequestRequest>
    {
        public UpdateLawsuitRequestRequestValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage(localizer["LawsuitRequestDescriptionMaxLength"])
                .When(x => !string.IsNullOrEmpty(x.Description));
        }
    }

    public class UpdateAttachmentCaseRequestValidator : AbstractValidator<UpdateAttachmentCaseRequest>
    {
        public UpdateAttachmentCaseRequestValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(localizer["AttachmentIdRequired"]);

            RuleFor(x => x.LkSecretLevelId)
                .NotEqual(Guid.Empty).WithMessage(localizer["InvalidAttachmentSecretLevelId"])
                .When(x => x.LkSecretLevelId.HasValue);
        }
    }

    public class UpdateCaseRelationRequestValidator : AbstractValidator<UpdateCaseRelationRequest>
    {
        public UpdateCaseRelationRequestValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.CaseRelationReference)
                .IsInEnum().WithMessage(localizer["InvalidCaseRelationReference"]);
        }
    }
}
