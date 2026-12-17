using _4EPlatform.Application.Features.Settings.RegulatoryDurations.Commands.Validation;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.Settings.RegulatoryDurations.Commands.UpdateRegulatoryDuration;

public class UpdateRegulatoryDurationCommandHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<UpdateRegulatoryDurationCommand, Result<UpdateRegulatoryDurationResponse>>
{
    /// <summary>
    /// Handles updating an existing regulatory duration record.
    /// Allows modifying the Arabic name, English name, and number of days.
    /// The RegulatoryDurationType cannot be changed — identity is determined by Id.
    /// </summary>
    public async Task<Result<UpdateRegulatoryDurationResponse>> Handle(UpdateRegulatoryDurationCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateRegulatoryDurationValidator(_sharedLocalizer, _unitOfWork);
        var validation = validator.Validate(request.Request);
        if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

        var regulatoryDuration = _unitOfWork.Repository<RegulatoryDuration>()
            .GetAllAsNoTracking(x => x.Id == request.Request.Id)
            .FirstOrDefault();

        if (regulatoryDuration is null)
            return Result<UpdateRegulatoryDurationResponse>.NotFound(_sharedLocalizer["NotFound"]);

        regulatoryDuration.NameAr = request.Request.NameAr;
        regulatoryDuration.NameEn = request.Request.NameEn;
        regulatoryDuration.NumberOfDays = request.Request.NumberOfDays;

        _unitOfWork.Repository<RegulatoryDuration>().UpdateAsync(regulatoryDuration);
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitAsync();

        return Result<UpdateRegulatoryDurationResponse>.Success(
            new UpdateRegulatoryDurationResponse
            {
                Data = new UpdateRegulatoryDurationDTO
                {
                    Id = regulatoryDuration.Id,
                    NameAr = regulatoryDuration.NameAr,
                    NameEn = regulatoryDuration.NameEn,
                    NumberOfDays = regulatoryDuration.NumberOfDays,
                    RegulatoryDurationType = regulatoryDuration.regulatoryDurationType
                }
            },
            _sharedLocalizer["UpdatedSuccessfully"]);
    }
}