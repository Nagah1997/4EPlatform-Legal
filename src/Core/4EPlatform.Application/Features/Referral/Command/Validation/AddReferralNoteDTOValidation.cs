using _4EPlatform.Application.Features.Referral.DTO;

namespace _4EPlatform.Application.Features.Referral.Command.Validation
{
    public class AddReferralNoteDTOValidation : AbstractValidator<List<AddReferralNoteDTO>>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public AddReferralNoteDTOValidation(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;




            RuleFor(x => x.Select(a => a.Note))
            .NotNull()
            .WithMessage(_stringLocalizer["NoteIsRequired"] ?? "Note is required");


        }
    }
}
