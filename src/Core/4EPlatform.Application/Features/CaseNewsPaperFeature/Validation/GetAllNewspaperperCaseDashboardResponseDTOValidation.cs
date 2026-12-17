using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.GetAllNewspaperperCaseDashboard;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Validation
{
    public class GetAllNewspaperperCaseDashboardResponseDTOValidation : AbstractValidator<GetAllNewspaperperCaseDashboardRequestDto>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public GetAllNewspaperperCaseDashboardResponseDTOValidation(IStringLocalizer<SharedResource> stringLocalizer)
        {

            _stringLocalizer = stringLocalizer;

            RuleFor(x => x.sourceType).NotEmpty().WithMessage(_stringLocalizer["sourceTypeIsRequired"]);

        }
    }
}
