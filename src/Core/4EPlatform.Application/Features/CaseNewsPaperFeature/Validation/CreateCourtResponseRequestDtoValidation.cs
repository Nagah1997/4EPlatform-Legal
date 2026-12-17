
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.CreateCourtResponse;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Validation
{
    public class CreateCourtResponseRequestDtoValidation : AbstractValidator<CreateCourtResponseRequestDto>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public CreateCourtResponseRequestDtoValidation(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            RuleFor(x => x.File).NotEmpty().WithMessage(_stringLocalizer["FileIsRequired"]);
            RuleFor(x => x.Note).NotEmpty().WithMessage(_stringLocalizer["NoteIsRequired"]);
            RuleFor(x => x.CaseStageId).NotEmpty().WithMessage(_stringLocalizer["CaseStageIdIsRequired"]);
        }
    }
}
