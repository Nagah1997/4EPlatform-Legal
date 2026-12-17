

namespace _4EPlatform.Application.Features.CaseCategory.Command.Insert
{
    public class InsertCaseCategoryHandler (IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<InsertCaseCategoryCommand, Result<InsertCaseCategoryRespnse>>
    {
        /// <summary>
        /// Handles inserting and updating Case Category.
        /// 
        /// - Validates that the case exists.
        /// - Adds new Categories that are not already linked to the case.
        /// - Marks removed Categories as Deleted (soft delete).
        /// - Ensures no duplication of active Categories.
        /// </summary>
        public async Task<Result<InsertCaseCategoryRespnse>> Handle(InsertCaseCategoryCommand request, CancellationToken cancellationToken)
        {
            var requestCategoryIds =
                request.Request.CategoryIds?.ToList() ?? new List<Guid>();

            var caseExists = await _unitOfWork.Repository<Domain.Models.CaseModels.Case>()
                .GetAllAsNoTracking(s => s.Id == request.Request.CaseId)
                .AnyAsync(cancellationToken);

            if (!caseExists)
                return Result.Error(_sharedLocalizer["NotFound"]);

            var CaseCategories = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseCategory>()
                .GetAllAsTracking(s => s.CaseId == request.Request.CaseId)
                .ToListAsync(cancellationToken);

            var categoriesToAdd = new List<Domain.Models.CaseModels.CaseCategory>();

            requestCategoryIds.ForEach(keyId =>
            {
                var existing = CaseCategories.FirstOrDefault(x =>
                    x.CategoryId == keyId && x.State == State.NotDeleted);

                if (existing == null)
                {
                    categoriesToAdd.Add(new Domain.Models.CaseModels.CaseCategory
                    {
                        CaseId = request.Request.CaseId,
                        CategoryId = keyId
                    });
                }
            });

            CaseCategories
                .Where(x => x.State == State.NotDeleted &&
                            !requestCategoryIds.Contains(x.CategoryId))
                .ToList()
                .ForEach(x =>
                {
                    x.State = State.Deleted;
                });

            if (categoriesToAdd.Any())
                await _unitOfWork.Repository<Domain.Models.CaseModels.CaseCategory>()
                    .AddRangeAsync(categoriesToAdd);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result.Success(
                new InsertCaseCategoryRespnse(),
                _sharedLocalizer["AddedSuccessfully"]);
        }
    }
}
