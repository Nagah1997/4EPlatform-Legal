using _4EPlatform.Application.Features.Settings.CaseDirections.Commands.Validation;

namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.UpdateCaseDirection;

public class UpdateCaseDirectionHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<UpdateCaseDirectionCommand, Result<UpdateCaseDirectionResponse>>
{
    /// <summary>
    /// Handles updating an existing case direction.
    /// Prevents update if the record is a system seed (IsSeed = true).
    /// Validates input and ensures name uniqueness excluding the current record.
    /// </summary>
    public async Task<Result<UpdateCaseDirectionResponse>> Handle(
        UpdateCaseDirectionCommand request,
        CancellationToken cancellationToken)
    {
        var validator = new UpdateCaseDirectionValidator(_sharedLocalizer, _unitOfWork);
        var validation = validator.Validate(request.Request);
        if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

        var caseDirection = _unitOfWork.Repository<Domain.Models.LookUps.CaseDirection>()
            .GetAllAsNoTracking(x => x.Id == request.Request.Id)
            .FirstOrDefault();

        if (caseDirection is null)
            return Result<UpdateCaseDirectionResponse>.NotFound(_sharedLocalizer["NotFound"]);

        caseDirection.NameAr = request.Request.NameAr;
        caseDirection.NameEn = request.Request.NameEn;

        _unitOfWork.Repository<Domain.Models.LookUps.CaseDirection>().UpdateAsync(caseDirection);
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitAsync();

        return Result<UpdateCaseDirectionResponse>.Success(
            new UpdateCaseDirectionResponse
            {
                Data = new UpdateCaseDirectionDto
                {
                    Id = caseDirection.Id,
                    NameAr = caseDirection.NameAr,
                    NameEn = caseDirection.NameEn
                }
            },_sharedLocalizer["UpdatedSuccessfully"]);
    }
}