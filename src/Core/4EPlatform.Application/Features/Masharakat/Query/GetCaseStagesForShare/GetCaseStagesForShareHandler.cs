using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.Application.Features.Masharakat.Query.GetCaseStagesForShare.Dtos;
using AutoMapper.QueryableExtensions;

namespace _4EPlatform.Application.Features.Masharakat.Query.GetCaseStagesForShare
{
    /// <summary>
    /// Handler for processing <see cref="GetCaseStagesForShareQuery"/> to fetch case stages for external sharing.
    /// </summary>
    public class GetCaseStagesForShareHandler : IRequestHandler<GetCaseStagesForShareQuery, Result<GetCaseStagesForShareResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IMapper _mapper;

        public GetCaseStagesForShareHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> localizer,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
            _mapper = mapper;
        }

        public async Task<Result<GetCaseStagesForShareResponse>> Handle(GetCaseStagesForShareQuery request, CancellationToken cancellationToken)
        {
            var mappedStages = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x => x.CaseId == request.Request.CaseId)
                .ProjectTo<SharedCaseStageDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            var finalReports = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseNewsPaperModels.CaseNewsPaper>()
                .GetAllAsNoTracking(x =>
                    x.CaseId == request.Request.CaseId &&
                    x.CaseNewsPaperType == _4EPlatform.Domain.CaseNewsPaperType.FinalReport)
                .ProjectTo<_4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper.GetNewsPaperDtoResponse>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            if (!mappedStages.Any() && !finalReports.Any())
                return Result<GetCaseStagesForShareResponse>.Success(new GetCaseStagesForShareResponse(), _localizer["RetrievedSuccessfully"]);

            var response = new GetCaseStagesForShareResponse
            {
                PleadingStages = mappedStages.Where(x => !x.IsExecution).ToList(),
                ExecutionStages = mappedStages.Where(x => x.IsExecution).ToList(),
                FinalReports = finalReports
            };

            return Result<GetCaseStagesForShareResponse>.Success(response, _localizer["RetrievedSuccessfully"]);
        }
    }
}