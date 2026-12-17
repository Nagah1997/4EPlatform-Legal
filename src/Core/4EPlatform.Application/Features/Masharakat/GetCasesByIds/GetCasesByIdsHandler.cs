using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;

namespace _4EPlatform.Application.Features.Masharakat.GetCasesByIds
{
    /// <summary>
    /// Handler for processing <see cref="GetCasesByIdsQuery"/> to retrieve multiple case summaries by ID list.
    /// </summary>
    public class GetCasesByIdsHandler : IRequestHandler<GetCasesByIdsQuery, Result<List<GetCasesByIdsResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetCasesByIdsHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        public async Task<Result<List<GetCasesByIdsResponse>>> Handle(GetCasesByIdsQuery request, CancellationToken cancellationToken)
        {
            var cases = _unitOfWork
                .Repository<Case>()
                .GetAllAsNoTracking(x => request.Ids.Contains(x.Id))
                .Select(x =>
            new GetCasesByIdsResponse
            {
                Id = x.Id.ToString(),
                Code = x.Code,
                TransactionNumber = x.TracsactionNumber,
                CaseName = x.CaseName,
                PleadingType = (int?)x.CaseStages.FirstOrDefault(s => s.CaseStageStatus == CaseStageStatus.Inprogress).LKPleadingStage.pleadingType,
                LKSecertLevelId = x.LKSecertLevelId.ToString()
            }).ToList();
            if (!cases.Any())
            {
                return Result<List<GetCasesByIdsResponse>>.Success(new List<GetCasesByIdsResponse>(), _sharedLocalizer["RetrievedSuccessfully"]);
            }
            return Result<List<GetCasesByIdsResponse>>.Success(
              cases,
              _sharedLocalizer["RetrievedSuccessfully"]
            );
        }
    }
}
