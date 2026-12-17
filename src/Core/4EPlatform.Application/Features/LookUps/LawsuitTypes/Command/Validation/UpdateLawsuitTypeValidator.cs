using _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.UpdateLawsuitType;
using _4EPlatform.Application.Resources;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.Validation;

public class UpdateLawsuitTypeValidator : AbstractValidator<UpdateLawsuitTypeRequest>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStringLocalizer<SharedResource> _stringLocalizer;

    public UpdateLawsuitTypeValidator(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _stringLocalizer = stringLocalizer;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(_stringLocalizer["LawsuitTypeIdIsRequired"]);

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage(_stringLocalizer["ArabicNameIsRequired"])
            .MaximumLength(200).WithMessage(_stringLocalizer["ArabicNameMaxLength"])
            .Must((request, nameAr) => BeUniqueNameAr(request.Id, nameAr))
            .WithMessage(_stringLocalizer["ArabicNameAlreadyExists"]);

        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage(_stringLocalizer["EnglishNameIsRequired"])
            .MaximumLength(200).WithMessage(_stringLocalizer["EnglishNameMaxLength"])
            .Must((request, nameEn) => BeUniqueNameEn(request.Id, nameEn))
            .WithMessage(_stringLocalizer["EnglishNameAlreadyExists"]);
    }
    private bool BeUniqueNameAr(Guid id, string nameAr)
        => _unitOfWork.Repository<LawsuitType>()
            .GetAllAsNoTracking(x => x.NameAr == nameAr && x.Id != id)
            .FirstOrDefault() == null;

    private bool BeUniqueNameEn(Guid id, string nameEn)
        => _unitOfWork.Repository<LawsuitType>()
            .GetAllAsNoTracking(x => x.NameEn == nameEn && x.Id != id)
            .FirstOrDefault() == null;
}