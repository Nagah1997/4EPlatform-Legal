using _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.DeleteLawsuitType;
using _4EPlatform.Application.Resources;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.Validation;

public class DeleteLawsuitTypeValidator : AbstractValidator<DeleteLawsuitTypeRequest>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStringLocalizer<SharedResource> _stringLocalizer;

    public DeleteLawsuitTypeValidator(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _stringLocalizer = stringLocalizer;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(_stringLocalizer["LawsuitTypeIdIsRequired"])
            .Must(Exist).WithMessage(_stringLocalizer["LawsuitTypeNotFound"])
            .Must(NotSeed).WithMessage(_stringLocalizer["CannotDeleteSeedRecord"]);
    }

    private bool Exist(Guid id)
        => _unitOfWork.Repository<LawsuitType>()
            .GetAllAsNoTracking(x => x.Id == id)
            .FirstOrDefault() != null;

    private bool NotSeed(Guid id)
    {
        var lawsuitType = _unitOfWork.Repository<LawsuitType>()
            .GetAllAsNoTracking(x => x.Id == id)
            .FirstOrDefault();

        return lawsuitType != null && !lawsuitType.IsSeed;
    }
}