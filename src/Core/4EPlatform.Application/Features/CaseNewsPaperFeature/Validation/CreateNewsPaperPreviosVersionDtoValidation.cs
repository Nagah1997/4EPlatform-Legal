using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.CreateNewsPaperPreviosVersion;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Validation
{
    public class CreateNewsPaperPreviosVersionDtoValidation : AbstractValidator<CreateNewsPaperPreviosVersionDto>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public CreateNewsPaperPreviosVersionDtoValidation(IStringLocalizer<SharedResource> Localizer)
        {
            _stringLocalizer = Localizer;

            RuleFor(x => x.NewsPaperId).NotEmpty().WithMessage(Localizer["NewsPaperIdIsRequired"]);
            RuleFor(x => x.Comment).NotEmpty().WithMessage(Localizer["CommentIsRequired"]);


        }
    }
}
