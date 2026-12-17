using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Validation
{
    public class GetNewsPaperByIdValidation : AbstractValidator<GetNewsPaperDtoRequest>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public GetNewsPaperByIdValidation(IStringLocalizer<SharedResource> Localizer)
        {
            _stringLocalizer = Localizer;

            RuleFor(x => x.NewsPaperId).NotEmpty().WithMessage(Localizer["NewsPaperIdIsRequired"]);

        }
    }
}
