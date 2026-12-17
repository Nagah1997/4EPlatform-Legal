using _4EPlatform.Application.Features.Settings.RegulatoryDurations.Queries.Validation;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.Settings.RegulatoryDurations.Queries.GetByRegulatoryDurationType;

public class GetByRegulatoryDurationTypeHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<GetByRegulatoryDurationTypeQuery, Result<GetByRegulatoryDurationTypeResponse>>
{
    /// <summary>
    /// Retrieves a regulatory duration record by its RegulatoryDurationType enum value.
    /// Returns Id, Arabic name, English name, number of days, and the regulatory duration type.
    /// </summary>
    public async Task<Result<GetByRegulatoryDurationTypeResponse>> Handle(
        GetByRegulatoryDurationTypeQuery request,
        CancellationToken cancellationToken)
    {
        var validator = new GetByRegulatoryDurationTypeValidator(_sharedLocalizer);
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

        var regulatoryDuration = _unitOfWork.Repository<RegulatoryDuration>()
            .GetAllAsNoTracking(x => x.regulatoryDurationType == request.RegulatoryDurationType)
            .Select(x => new GetByRegulatoryDurationTypeDTO
            {
                Id = x.Id,
                NameAr = x.NameAr,
                NameEn = x.NameEn,
                NumberOfDays = x.NumberOfDays,
                RegulatoryDurationType = x.regulatoryDurationType
            })
            .FirstOrDefault();

        if (regulatoryDuration is null)
            return Result<GetByRegulatoryDurationTypeResponse>.NotFound(_sharedLocalizer["NotFound"]);

        return Result<GetByRegulatoryDurationTypeResponse>.Success(
            new GetByRegulatoryDurationTypeResponse
            {
                Data = regulatoryDuration
            },
            _sharedLocalizer["RetrievedSuccessfully"]);
    }
}