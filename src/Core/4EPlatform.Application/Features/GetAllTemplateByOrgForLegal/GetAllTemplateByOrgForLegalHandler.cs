using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.GetAllTemplateByOrgForLegal
{
    /// <summary>
    /// Handles retrieving template information for legal entities,
    /// including counting related case newspapers based on template ID
    /// and optional case newspaper type filtering.
    /// </summary>
    public class GetAllTemplateByOrgForLegalHandler
        : IRequestHandler<
            GetAllTemplateByOrgForLegalQuery,
            Result<GetAllTemplateByOrgForLegalResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="GetAllTemplateByOrgForLegalHandler"/> class.
        /// </summary>
        public GetAllTemplateByOrgForLegalHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        public async Task<Result<GetAllTemplateByOrgForLegalResponse>> Handle(GetAllTemplateByOrgForLegalQuery request, CancellationToken cancellationToken)
        {
            var requests = request.Dtos.GroupBy(x => new { x.TemplateId, x.CaseNewsPaperType })
                                       .Select(g => g.First())
                                       .ToList();

            // Fetch a simple, translatable filter on TemplateId only (DB-side)
            var templateIds = requests.Select(r => r.TemplateId).ToHashSet();

            var caseNewsPapersRaw = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(x => x.TemplateId.HasValue && templateIds.Contains(x.TemplateId!.Value))
                .Select(x => new
                {
                    TemplateId = x.TemplateId!.Value,
                    CaseNewsPaperType = x.CaseNewsPaperType,

                    Departments = x.CaseNewsPaperDepartments
                        .Select(d => new CaseNewsPaperDepartmentDto
                        {
                            CaseNewsPaperDepartmentID = d.Id,
                            DepartmentIdentity = d.DepartmentIdentity,
                            CaseNewsPaperId = d.CaseNewsPaperId,

                            CaseNewsPaperFields = d.CaseNewsPaperFields
                                .Select(f => new CaseNewsPaperFieldDto
                                {
                                    CaseNewsPaperFieldID = f.Id,
                                    FiledIdentity = f.FiledIdentity,
                                    CaseNewsPaperFieldOptinDto = f.CaseNewsPaperFieldOptins.Select(q => new CaseNewsPaperFieldOptinDto
                                    { CaseNewsPaperFieldOptinId = q.Id, CaseNewsPaperFieldOptinIdentity = q.CaseNewsPaperFieldId }).ToList(),
                                })
                                .ToList()
                        })
                        .ToList()
                })
                .ToListAsync();

            // Apply the complex type-matching logic client-side (not translatable to SQL)
            var caseNewsPapers = caseNewsPapersRaw
                .Where(x => requests.Any(r => r.TemplateId == x.TemplateId
                    && (r.CaseNewsPaperType == 0 || (int)x.CaseNewsPaperType + 3 == (int)r.CaseNewsPaperType)))
                .ToList();

            var responseDtos = requests
                .Select(requestItem =>
                {
                    var relatedItems = caseNewsPapers.Where(x => x.TemplateId == requestItem.TemplateId && (requestItem.CaseNewsPaperType == 0 || (int)x.CaseNewsPaperType + 3 == (int)requestItem.CaseNewsPaperType))
                                                     .ToList();
                    return new GetAllTemplateByOrgForLegalDTO
                    {
                        TemplatId = requestItem.TemplateId,
                        RelatedCount = relatedItems.Count,
                        CaseNewsPaperDepartmentDto = relatedItems.SelectMany(x => x.Departments).ToList()
                    };
                })
                .ToList();

            var response = new GetAllTemplateByOrgForLegalResponse
            {
                Dtos = responseDtos,
                Message = _sharedLocalizer["GetAllTemplateByOrgForLegal_Success"]
            };


            return Result<GetAllTemplateByOrgForLegalResponse>.Success(response);
        }
    }
}