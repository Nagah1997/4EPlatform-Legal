using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.CreatePublicReferral;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Validation
{
    public class CreatePublicReferralDtoValidation : AbstractValidator<CreatePublicReferralDto>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public CreatePublicReferralDtoValidation(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;

            RuleFor(x => x.NewsPaperId).NotEmpty().WithMessage(_stringLocalizer["NewsPaperIdIsRequired"]);
            RuleFor(x => x.Comment).NotEmpty().WithMessage(_stringLocalizer["CommentIsRequired"]);

        }
    }
}
