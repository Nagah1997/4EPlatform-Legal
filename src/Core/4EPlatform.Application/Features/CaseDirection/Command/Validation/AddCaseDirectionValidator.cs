using _4EPlatform.Application.Features.Settings.CaseDirections.Commands.AddCaseDirection;
using _4EPlatform.Application.Resources;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.Validation;

public class AddCaseDirectionValidator : AbstractValidator<AddCaseDirectionRequest>
{
    private readonly IStringLocalizer<SharedResource> _stringLocalizer;
    private readonly IUnitOfWork _unitOfWork;

    public AddCaseDirectionValidator(
        IStringLocalizer<SharedResource> stringLocalizer,
        IUnitOfWork unitOfWork)
    {
        _stringLocalizer = stringLocalizer;
        _unitOfWork = unitOfWork;

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage(_stringLocalizer["ArabicNameIsRequired"])
            .MaximumLength(200).WithMessage(_stringLocalizer["ArabicNameMaxLength"])
            .Must(nameAr => !_unitOfWork.Repository<_4EPlatform.Domain.Models.LookUps.CaseDirection>()
                .GetAllAsNoTracking(x => x.NameAr == nameAr).Any())
            .WithMessage(_stringLocalizer["ArabicNameAlreadyExists"]);

        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage(_stringLocalizer["EnglishNameIsRequired"])
            .MaximumLength(200).WithMessage(_stringLocalizer["EnglishNameMaxLength"])
            .Must(nameEn => !_unitOfWork.Repository<_4EPlatform.Domain.Models.LookUps.CaseDirection>()
                .GetAllAsNoTracking(x => x.NameEn == nameEn).Any())
            .WithMessage(_stringLocalizer["EnglishNameAlreadyExists"]);
    }
}