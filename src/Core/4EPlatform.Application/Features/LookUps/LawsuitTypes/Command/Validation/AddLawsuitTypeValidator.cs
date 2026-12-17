using _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.AddLawsuitType;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.Validation;

public class AddLawsuitTypeValidator : AbstractValidator<AddLawsuitTypeRequest>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStringLocalizer<SharedResource> _stringLocalizer;

    public AddLawsuitTypeValidator(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _stringLocalizer = stringLocalizer;

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage(_stringLocalizer["ArabicNameIsRequired"])
            .MaximumLength(200).WithMessage(_stringLocalizer["ArabicNameMaxLength"])
            .Must(BeUniqueNameAr).WithMessage(_stringLocalizer["ArabicNameAlreadyExists"]);

        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage(_stringLocalizer["EnglishNameIsRequired"])
            .MaximumLength(200).WithMessage(_stringLocalizer["EnglishNameMaxLength"])
            .Must(BeUniqueNameEn).WithMessage(_stringLocalizer["EnglishNameAlreadyExists"]);
    }

    /// Validates input data and ensures name uniqueness before persisting.
    private bool BeUniqueNameAr(string nameAr)
        => _unitOfWork.Repository<LawsuitType>()
            .GetAllAsNoTracking(x => x.NameAr == nameAr)
            .FirstOrDefault() == null;

    private bool BeUniqueNameEn(string nameEn)
        => _unitOfWork.Repository<LawsuitType>()
            .GetAllAsNoTracking(x => x.NameEn == nameEn)
            .FirstOrDefault() == null;
}