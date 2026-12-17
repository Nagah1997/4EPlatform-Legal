using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.NewsPaper.Query.GetRivalNewsPapers
{
    /// <summary>
    /// Handler for processing <see cref="GetRivalNewsPapersQuery"/> to fetch rival newspapers for a case stage.
    /// </summary>
    public class GetRivalNewsPapersHandler : IRequestHandler<GetRivalNewsPapersQuery, Result<GetRivalNewsPapersResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _responsePagination;

        public GetRivalNewsPapersHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _responsePagination = new ResponsePagination();
        }
        /// <summary>
        /// Retrieves rival newspapers for a specific case stage where SourceType is not BOG.
        /// </summary>
        /// <param name="request">Contains CaseStageId to filter newspapers.</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Paginated list of rival newspapers with their pleading stage details.</returns>
        public async Task<Result<GetRivalNewsPapersResponse>> Handle(GetRivalNewsPapersQuery request, CancellationToken cancellationToken)
        {
            var newspapers = new List<GetRivalNewsPapersDTO>();
            if (request.Request.Bog)
            {
                var CaseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                    .GetAllAsNoTracking(x=>x.Id == request.Request.CaseStageId)
                    .Include(x=>x.Case)
                    .FirstOrDefaultAsync();
                if(CaseStage == null)
                {
                    return Result<GetRivalNewsPapersResponse>.NotFound(_sharedLocalizer["CaseStageNotFound"]);
                }
                if (CaseStage.LkCaseStatus.LkCaseStatusType == LkCaseStatusType.Perspective)
                {

                   var PrevCaseStage = CaseStage.Case?.CaseStages.FirstOrDefault(x => x.ParentCaseStageId == CaseStage.Id);

                   var CaseStageId = (PrevCaseStage?.Id ==  null || PrevCaseStage.Id == Guid.Empty ) ? CaseStage.Id : PrevCaseStage.Id ;

                   

                    newspapers = await _unitOfWork.Repository<CaseNewsPaper>()
                      .GetAllAsNoTracking(n =>  n.CaseStageId == CaseStageId && n.SourceType == SourceType.BOG &&
                      (n.CaseNewsPaperType != CaseNewsPaperType.FinalReport),
                      request.Request.PageNumber, request.Request.PageSize, ref _responsePagination)
                      .Include(n => n.CaseStage)
                      .ThenInclude(cs => cs.LKPleadingStage)
                      .Include(x => x.Case)
                      .Select(n => new GetRivalNewsPapersDTO
                      {
                          Id = n.Id,
                          Name = n.Name,
                          CaseNewsPaperType = n.CaseNewsPaperType,
                          SourceType = n.SourceType,
                          PleadingStageNameAr = n.CaseStage.LKPleadingStage.NameAr,
                          PleadingStageNameEn = n.CaseStage.LKPleadingStage.NameEn
                      }).ToListAsync();
                }
                
            }
            else
            {

                newspapers = await _unitOfWork.Repository<CaseNewsPaper>()
                            .GetAllAsNoTracking(n => n.CaseStageId == request.Request.CaseStageId && n.SourceType != SourceType.BOG &&
                            !n.ReplyNewsPaperReplies.Any(a=>a.State == State.NotDeleted) && n.CaseNewsPaperType != CaseNewsPaperType.FinalReport,
                            request.Request.PageNumber, request.Request.PageSize, ref _responsePagination)
                            .Include(n => n.CaseStage)
                            .ThenInclude(cs => cs.LKPleadingStage)
                            .Select(n => new GetRivalNewsPapersDTO
                            {
                                Id = n.Id,
                                Name = n.Name,
                                SourceType = n.SourceType,  
                                CaseNewsPaperType = n.CaseNewsPaperType,
                                PleadingStageNameAr = n.CaseStage.LKPleadingStage.NameAr,
                                PleadingStageNameEn = n.CaseStage.LKPleadingStage.NameEn
                            }).ToListAsync();
            }

            if (!newspapers.Any())
                return Result<GetRivalNewsPapersResponse>.Success(
                    new GetRivalNewsPapersResponse
                    {
                        Data = new List<GetRivalNewsPapersDTO>(),
                        ResponsePagination = _responsePagination
                    },
                    _sharedLocalizer["RetrievedSuccessfully"]);

            return Result<GetRivalNewsPapersResponse>.Success(new GetRivalNewsPapersResponse
            {
                Data = newspapers,
                ResponsePagination = _responsePagination
            }, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
