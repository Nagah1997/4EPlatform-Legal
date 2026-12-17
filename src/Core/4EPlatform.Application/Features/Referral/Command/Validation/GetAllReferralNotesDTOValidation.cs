using _4EPlatform.Application.Features.Referral.DTO;

namespace _4EPlatform.Application.Features.Referral.Command.Validation
{
    public class GetAllReferralNotesDTOValidation : AbstractValidator<GetAllReferralNotesDTO>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public GetAllReferralNotesDTOValidation(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;



            RuleFor(x => x.CaseId)
            .NotEmpty()
            .WithMessage(_stringLocalizer["CaseIdRequired"] ?? "CaseId is required");


        }
    }
}
