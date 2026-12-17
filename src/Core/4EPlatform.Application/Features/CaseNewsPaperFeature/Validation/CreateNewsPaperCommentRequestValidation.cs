using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Comment;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Validation
{
    public class CreateNewsPaperCommentRequestValidation : AbstractValidator<CreateNewsPaperCommentRequestDto>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public CreateNewsPaperCommentRequestValidation(IStringLocalizer<SharedResource> Localizer)
        {
            _stringLocalizer = Localizer;

            RuleFor(x => x.NewsPaperId).NotEmpty().WithMessage(Localizer["NewsPaperIdIsRequired"]);

            RuleFor(x => x.Comment).NotEmpty().WithMessage(Localizer["CommentIsRequired"]);



        }
    }
}
