using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Validation
{
    public class AddNewsPaperReferralNoteDTOValidation : AbstractValidator<AddNewsPaperReferralNoteDTO>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public AddNewsPaperReferralNoteDTOValidation(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;

            RuleFor(x => x.NewsPaperId).NotEmpty().WithMessage(_stringLocalizer["NewsPaperIdIsRequired"]);
            RuleFor(x => x.Note).NotEmpty().WithMessage(_stringLocalizer["NoteIsRequired"]);

        }
    }
}
