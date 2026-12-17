using _4EPlatform.Application.Features.Settings.CaseDirections.Commands.DeleteCaseDirection;
using _4EPlatform.Application.Resources;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.Validation;

public class DeleteCaseDirectionValidator : AbstractValidator<DeleteCaseDirectionRequest>
{
    private readonly IStringLocalizer<SharedResource> _stringLocalizer;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCaseDirectionValidator(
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
                    .GetAllAsNoTracking(x => x.Id == id && !x.IsSeed).FirstOrDefault();
                return entity is not null;
            }).WithMessage(_stringLocalizer["CannotDeleteSeedRecord"]);
    }
}