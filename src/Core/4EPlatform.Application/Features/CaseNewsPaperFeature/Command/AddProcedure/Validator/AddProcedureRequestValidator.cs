using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddProcedure.Validator
{
    public class AddProcedureRequestValidator : AbstractValidator<AddProcedureRequest>
    {
        public AddProcedureRequestValidator(IStringLocalizer<SharedResource> stringLocalizer)
        {
            RuleFor(x => x.CaseStageId)
                .NotEmpty()
                .WithMessage(stringLocalizer["CaseStageIdRequired"]);

            //RuleFor(x => x.ExecutionProccessId)
            //    .NotEmpty()
            //    .WithMessage(stringLocalizer["ExecutionProccessIdRequired"]);



            RuleFor(x => x.Note)
                .NotEmpty()
                .WithMessage(stringLocalizer["NoteRequired"]);

            When(x => x.SourceType == SourceType.BOG, () =>
            {
                RuleFor(x => x.TemplateId)
                    .NotNull()
                    .WithMessage(stringLocalizer["TemplateIdRequired"]);
            });

            When(x => x.SourceType == SourceType.Rival, () =>
            {
                RuleFor(x => x.ProcedureAttachement)
                    .NotNull()
                    .WithMessage(stringLocalizer["ProcedureAttachmentRequired"]);
            });
        }
    }
}
