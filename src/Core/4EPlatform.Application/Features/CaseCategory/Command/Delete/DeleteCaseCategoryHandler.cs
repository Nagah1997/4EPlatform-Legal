


namespace _4EPlatform.Application.Features.CaseCategory.Command.Delete
{
    public class DeleteCaseCategoryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<DeleteCaseCategoryCommand, Result<DeleteCaseCategoryResponse>>
    {
        /// <summary>
        /// Handles deleting Case CaseCategory for a specific case.
        /// Retrieves all matching CaseCategory records based on CaseId and a list of CaseCategoryIds,
        /// marks them as deleted by updating their state,
        /// and saves the changes to the database.
        /// Returns an error if no matching records are found,
        /// otherwise returns a success result after deletion.
        /// </summary>
        public async Task<Result<DeleteCaseCategoryResponse>> Handle(DeleteCaseCategoryCommand request, CancellationToken cancellationToken)
        {
            var categories = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseCategory>()
                       .GetAllAsTracking(s => s.CaseId == request.Request.CaseId && request.Request.CategoryIds.Contains(s.CategoryId))
                       .ToListAsync();

            if (!categories.Any())
            {
                return Result.Error(_sharedLocalizer["NotFound"]);
            }

            foreach (var CaseCategory in categories)
            {
                CaseCategory.State = State.Deleted;
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result.Success(new DeleteCaseCategoryResponse(), _sharedLocalizer["DeletedSuccessfully"]);
        }
    }
}
