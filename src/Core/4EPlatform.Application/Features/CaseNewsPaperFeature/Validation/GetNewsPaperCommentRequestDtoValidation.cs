using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Comment;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Validation
{
    public class GetNewsPaperCommentRequestDtoValidation : AbstractValidator<GetNewsPaperCommentRequestDto>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public GetNewsPaperCommentRequestDtoValidation(IStringLocalizer<SharedResource> Localizer)
        {
            _stringLocalizer = Localizer;

            RuleFor(x => x.NewsPaperId).NotEmpty().WithMessage(Localizer["NewsPaperIdIsRequired"]);

            RuleFor(x => x.commentType).NotEmpty().WithMessage(Localizer["CommentTypeIsRequired"]);

        }
    }
}
