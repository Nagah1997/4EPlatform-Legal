using _4EPlatform.Application.Features.Settings.CaseDirections.Commands.Validation;

namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.AddCaseDirection;

public class AddCaseDirectionHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<AddCaseDirectionCommand, Result<AddCaseDirectionResponse>>
{
    /// <summary>
    /// Handles the creation of a new case direction.
    /// Validates input data and ensures name uniqueness before persisting.
    /// </summary>
    public async Task<Result<AddCaseDirectionResponse>> Handle(
        AddCaseDirectionCommand request,
        CancellationToken cancellationToken)
    {
        var validator = new AddCaseDirectionValidator(_sharedLocalizer, _unitOfWork);
        var validation = validator.Validate(request.Request);
        if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

        var caseDirection = new Domain.Models.LookUps.CaseDirection
        {
            NameAr = request.Request.NameAr,
            NameEn = request.Request.NameEn,
            IsSeed = false
        };

        await _unitOfWork.Repository<_4EPlatform.Domain.Models.LookUps.CaseDirection>().AddAsync(caseDirection);
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitAsync();

        return Result<AddCaseDirectionResponse>.Success(
            new AddCaseDirectionResponse
            {
                Data = new AddCaseDirectionDto
                {
                    Id = caseDirection.Id,
                    NameAr = caseDirection.NameAr,
                    NameEn = caseDirection.NameEn
                }
            },
            _sharedLocalizer["AddedSuccessfully"]);
    }
}