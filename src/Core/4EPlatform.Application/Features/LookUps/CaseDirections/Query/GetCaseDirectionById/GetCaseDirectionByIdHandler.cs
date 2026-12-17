using _4EPlatform.Application.Features.Settings.CaseDirections.Queries.Validation;

namespace _4EPlatform.Application.Features.Settings.CaseDirections.Queries.GetCaseDirectionById;

public class GetCaseDirectionByIdQueryHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<GetCaseDirectionByIdQuery, Result<GetCaseDirectionByIdResponse>>
{
    /// <summary>
    /// Retrieves a single case direction by its unique identifier.
    /// </summary>
    public async Task<Result<GetCaseDirectionByIdResponse>> Handle(
        GetCaseDirectionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var validator = new GetCaseDirectionByIdValidator(_sharedLocalizer);
        var validation = validator.Validate(request.Request);
        if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

        var data = _unitOfWork.Repository<Domain.Models.LookUps.CaseDirection>()
            .GetAllAsNoTracking(x => x.Id == request.Request.Id)
            .Select(x => new GetCaseDirectionByIdDto
            {
                Id = x.Id,
                NameAr = x.NameAr,
                NameEn = x.NameEn,
                IsSeed = x.IsSeed
            }).FirstOrDefault();

        if (data == null)
            return Result<GetCaseDirectionByIdResponse>.NotFound(_sharedLocalizer["CaseDirectionNotFound"]);

        return Result<GetCaseDirectionByIdResponse>.Success(
            new GetCaseDirectionByIdResponse { Data = data },
            _sharedLocalizer["RetrievedSuccessfully"]);
    }
}