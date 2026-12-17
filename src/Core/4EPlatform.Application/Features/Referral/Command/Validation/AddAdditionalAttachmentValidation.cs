using _4EPlatform.Application.Features.Referral.DTO;

namespace _4EPlatform.Application.Features.Referral.Command.Validation
{
    public class AddAdditionalAttachmentValidation : AbstractValidator<List<AddAdditionalAttachmentDTO>>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public AddAdditionalAttachmentValidation(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;



            RuleFor(x => x.Select(a => a.LkAttachmentTypeId))
            .NotEmpty()
            .WithMessage(_stringLocalizer["FileTybeIsRequired"] ?? "File Tybe is required");

            RuleFor(x => x.Select(a => a.LkSecretLevelId))
            .NotEmpty()
            .WithMessage(_stringLocalizer["SecretLevelIsRequired"] ?? "SecretLevel is required");

        }
    }
}
