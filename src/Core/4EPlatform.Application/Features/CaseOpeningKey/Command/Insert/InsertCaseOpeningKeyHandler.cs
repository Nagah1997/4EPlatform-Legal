

namespace _4EPlatform.Application.Features.CaseOpeningKey.Command.Insert
{
    public class InsertCaseOpeningKeyHandler (IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<InsertCaseOpeningKeyCommand, Result<InsertCaseOpeningKeyRespnse>>
    {
        /// <summary>
        /// Handles inserting and updating Case Opening Keys.
        /// 
        /// - Validates that the case exists.
        /// - Adds new OpeningKeys that are not already linked to the case.
        /// - Marks removed OpeningKeys as Deleted (soft delete).
        /// - Ensures no duplication of active OpeningKeys.
        /// </summary>
        public async Task<Result<InsertCaseOpeningKeyRespnse>> Handle(InsertCaseOpeningKeyCommand request, CancellationToken cancellationToken)
        {
            var requestOpeningKeyIds =
                request.Request.OpeningKeyIds?.ToList() ?? new List<Guid>();

            var caseExists = await _unitOfWork.Repository<Domain.Models.CaseModels.Case>()
                .GetAllAsNoTracking(s => s.Id == request.Request.CaseId)
                .AnyAsync(cancellationToken);

            if (!caseExists)
                return Result.Error(_sharedLocalizer["NotFound"]);

            var caseOpeningKeys = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseOpeningKey>()
                .GetAllAsTracking(s => s.CaseId == request.Request.CaseId)
                .ToListAsync(cancellationToken);

            var openingKeysToAdd = new List<Domain.Models.CaseModels.CaseOpeningKey>();

            requestOpeningKeyIds.ForEach(keyId =>
            {
                var existing = caseOpeningKeys.FirstOrDefault(x =>
                    x.OpeningKeyId == keyId && x.State == State.NotDeleted);

                if (existing == null)
                {
                    openingKeysToAdd.Add(new Domain.Models.CaseModels.CaseOpeningKey
                    {
                        CaseId = request.Request.CaseId,
                        OpeningKeyId = keyId
                    });
                }
            });

            caseOpeningKeys
                .Where(x => x.State == State.NotDeleted &&
                            !requestOpeningKeyIds.Contains(x.OpeningKeyId))
                .ToList()
                .ForEach(x =>
                {
                    x.State = State.Deleted;
                });

            if (openingKeysToAdd.Any())
                await _unitOfWork.Repository<Domain.Models.CaseModels.CaseOpeningKey>()
                    .AddRangeAsync(openingKeysToAdd);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result.Success(
                new InsertCaseOpeningKeyRespnse(),
                _sharedLocalizer["AddedSuccessfully"]);
        }
    }
}
