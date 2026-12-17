using _4EPlatform.Application.Features.Settings.CaseDirections.Commands.UpdateCaseDirection;
using _4EPlatform.Application.Resources;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.Validation;

public class UpdateCaseDirectionValidator : AbstractValidator<UpdateCaseDirectionRequest>
{
    private readonly IStringLocalizer<SharedResource> _stringLocalizer;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCaseDirectionValidator(
        IStringLocalizer<SharedResource> stringLocalizer,
        IUnitOfWork unitOfWork)
    {
        _stringLocalizer = stringLocalizer;
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(_stringLocalizer["CaseDirectionIdIsRequired"])
            .Must(id =>
            {
                var entity = _unitOfWork.Repository<Domain.Models.LookUps.CaseDirection>()
                    .GetAllAsNoTracking(x => x.Id == id).FirstOrDefault();
                return entity is not null;
            }).WithMessage(_stringLocalizer["CaseDirectionNotFound"])
            .Must(id =>
            {
                var entity = _unitOfWork.Repository<Domain.Models.LookUps.CaseDirection>()
                    .GetAllAsNoTracking(x => x.Id == id).FirstOrDefault();
                return entity is not null && !entity.IsSeed;
            }).WithMessage(_stringLocalizer["CannotUpdateSeedRecord"]);

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage(_stringLocalizer["ArabicNameIsRequired"])
            .MaximumLength(200).WithMessage(_stringLocalizer["ArabicNameMaxLength"])
            .Must((request, nameAr) => !_unitOfWork.Repository<Domain.Models.LookUps.CaseDirection>()
                .GetAllAsNoTracking(x => x.NameAr == nameAr && x.Id != request.Id).Any())
            .WithMessage(_stringLocalizer["ArabicNameAlreadyExists"]);

        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage(_stringLocalizer["EnglishNameIsRequired"])
            .MaximumLength(200).WithMessage(_stringLocalizer["EnglishNameMaxLength"])
            .Must((request, nameEn) => !_unitOfWork.Repository<Domain.Models.LookUps.CaseDirection>()
                .GetAllAsNoTracking(x => x.NameEn == nameEn && x.Id != request.Id).Any())
            .WithMessage(_stringLocalizer["EnglishNameAlreadyExists"]);
    }
}