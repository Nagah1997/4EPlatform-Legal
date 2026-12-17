using _4EPlatform.Application.Features.Settings.RegulatoryDurations.Commands.UpdateRegulatoryDuration;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.Settings.RegulatoryDurations.Commands.Validation;

public class UpdateRegulatoryDurationValidator : AbstractValidator<UpdateRegulatoryDurationRequest>
{
    private readonly IStringLocalizer<SharedResource> _stringLocalizer;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateRegulatoryDurationValidator(
        IStringLocalizer<SharedResource> stringLocalizer,
        IUnitOfWork unitOfWork)
    {
        _stringLocalizer = stringLocalizer;
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Id)
            .Must(id => id != Guid.Empty)
            .WithMessage(_stringLocalizer["RegulatoryDurationIdRequired"]);

        RuleFor(x => x.NameAr)
            .NotEmpty()
            .WithMessage(_stringLocalizer["ArabicNameRequired"])
            .MaximumLength(200)
            .WithMessage(_stringLocalizer["ArabicNameMaxLength"]);

        RuleFor(x => x.NameEn)
            .NotEmpty()
            .WithMessage(_stringLocalizer["EnglishNameRequired"])
            .MaximumLength(200)
            .WithMessage(_stringLocalizer["EnglishNameMaxLength"]);

        RuleFor(x => x.NumberOfDays)
            .GreaterThan(0)
            .WithMessage(_stringLocalizer["NumberOfDaysMustBeGreaterThanZero"]);

        RuleFor(s => s)
            .Must(s =>
            {
                var entity = _unitOfWork.Repository<RegulatoryDuration>()
                    .GetAllAsNoTracking(x => x.Id == s.Id)
                    .FirstOrDefault();
                return entity != null;
            }).WithMessage(_stringLocalizer["NotFound"]);
    }
}