using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Defence;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Validation
{
    public class RequestNewsPaperDefenceDtoValidation : AbstractValidator<RequestNewsPaperDefenceDto>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public RequestNewsPaperDefenceDtoValidation(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;

            RuleFor(x => x.NewsPaperId).NotEmpty().WithMessage(_stringLocalizer["NewsPaperIdIsRequired"]);

        }
    }
}
