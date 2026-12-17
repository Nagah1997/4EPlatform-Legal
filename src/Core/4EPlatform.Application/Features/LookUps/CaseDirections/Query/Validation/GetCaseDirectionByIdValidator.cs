using _4EPlatform.Application.Features.Settings.CaseDirections.Queries.GetCaseDirectionById;
using _4EPlatform.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.Settings.CaseDirections.Queries.Validation;

public class GetCaseDirectionByIdValidator : AbstractValidator<GetCaseDirectionByIdRequest>
{
    public GetCaseDirectionByIdValidator(IStringLocalizer<SharedResource> stringLocalizer)
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(stringLocalizer["CaseDirectionIdIsRequired"]);
    }
}