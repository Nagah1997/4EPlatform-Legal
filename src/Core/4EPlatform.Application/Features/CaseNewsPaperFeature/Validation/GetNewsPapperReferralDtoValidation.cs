using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Validation
{
    public class GetNewsPapperReferralDtoValidation : AbstractValidator<RequestNewsPaperRefferalDto>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public GetNewsPapperReferralDtoValidation(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;

            RuleFor(x => x.NewsPaperId).NotEmpty().WithMessage(_stringLocalizer["NewsPaperIdIsRequired"]);

        }
    }
}
