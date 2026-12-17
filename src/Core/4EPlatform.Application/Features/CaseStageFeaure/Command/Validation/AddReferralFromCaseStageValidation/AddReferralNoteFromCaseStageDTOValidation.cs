using _4EPlatform.Application.Features.CaseStageFeaure.DTO.AddReferralFromCaseStageDTOS;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation.AddReferralFromCaseStageValidation
{
    internal class AddReferralNoteFromCaseStageDTOValidation : AbstractValidator<List<AddReferralNoteFromCaseStageDTO>>
    {
        public AddReferralNoteFromCaseStageDTOValidation(IStringLocalizer<SharedResource> shareLocalizer)
        {
            RuleFor(x => x.Select(a => a.Note))
                .NotNull()
                .NotEmpty()
                .WithMessage(shareLocalizer["NoteRequired"]);



        }
    }
}
