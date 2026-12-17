using _4EPlatform.Application.Features.Settings.RegulatoryDurations.Queries.GetByRegulatoryDurationType;

namespace _4EPlatform.Application.Features.Settings.RegulatoryDurations.Queries.Validation;

public class GetByRegulatoryDurationTypeValidator : AbstractValidator<GetByRegulatoryDurationTypeQuery>
{
    public GetByRegulatoryDurationTypeValidator(IStringLocalizer<SharedResource> stringLocalizer)
    {
        RuleFor(x => x.RegulatoryDurationType)
            .Must(x => Enum.IsDefined(typeof(RegulatoryDurationType), x))
            .WithMessage(stringLocalizer["InvalidRegulatoryDurationType"]);
    }
}