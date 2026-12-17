using _4EPlatform.Application.Features.Settings.LawsuitTypes.Queries.GetLawsuitTypeById;

namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Queries.Validation;

public class GetLawsuitTypeByIdValidator : AbstractValidator<GetLawsuitTypeByIdRequest>
{
    private readonly IStringLocalizer<SharedResource> _stringLocalizer;

    public GetLawsuitTypeByIdValidator(IStringLocalizer<SharedResource> stringLocalizer)
    {
        _stringLocalizer = stringLocalizer;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(_stringLocalizer["LawsuitTypeIdIsRequired"]);
    }
}