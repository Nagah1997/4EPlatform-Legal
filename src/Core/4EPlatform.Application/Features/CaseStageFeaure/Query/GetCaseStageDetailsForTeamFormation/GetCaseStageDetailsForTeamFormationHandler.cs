using _4EPlatform.Application.Features.CaseFeatures.Query.Dto;
using _4EPlatform.Application.Features.CaseStageFeaure.DTO;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageDetailsForTeamFormation
{
    public class GetCaseStageDetailsForTeamFormationHandler
        : IRequestHandler<GetCaseStageDetailsForTeamFormationQuery, Result<GetCaseStageDetailsForTeamFormationResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetCaseStageDetailsForTeamFormationHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Retrieves case stage details required for the team formation process, including stage type, status, and court information.
        /// </summary>
        public async Task<Result<GetCaseStageDetailsForTeamFormationResponse>> Handle(
            GetCaseStageDetailsForTeamFormationQuery request,
            CancellationToken cancellationToken)
        {
            var caseStageDetails = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x =>
                    x.State != State.Deleted &&
                    x.CaseId == request.Request.CaseId &&
                    (x.LKPleadingStage.pleadingType == pleadingType.SubmittingAPerformanceClaim ||
                     x.LKPleadingStage.pleadingType == pleadingType.RequestToContestImplementation ||
                     x.LKPleadingStage.pleadingType == pleadingType.JudicialEnforcement) &&
                    x.CaseStageStatus == CaseStageStatus.Inprogress)
                .OrderByDescending(x => x.Index ?? 0)
                .ThenByDescending(x => x.CreatedOn)
                .Select(x => new GetCaseStageDetailsForTeamFormationDto
                {
                    Id = x.Id,
                    ExectionDocument = x.ExectionDocument,
                    JudgmentNumber = x.JudgmentNumber,
                    FilePath = x.FilePath,
                    FileName = x.FileName,
                    IsClaimed = x.IsClaimed,
                    TracsactionNumber = x.Case.TracsactionNumber,
                    CaseStatus = x.Case.CaseStatus,
                    NewspaperName = x.CaseNewsPapers
                        .Where(n => n.State != State.Deleted &&
                                    n.SourceType == SourceType.Rival &&
                                    n.CaseNewsPaperType == CaseNewsPaperType.NewPaper)
                        .OrderByDescending(n => n.CreatedOn)
                        .Select(n => n.Name)
                        .FirstOrDefault(),
                    NewspaperPath = x.CaseNewsPapers
                        .Where(n => n.State != State.Deleted &&
                                    n.SourceType == SourceType.Rival &&
                                    n.CaseNewsPaperType == CaseNewsPaperType.NewPaper)
                        .OrderByDescending(n => n.CreatedOn)
                        .Select(n => n.FilePath)
                        .FirstOrDefault(),
                    LKPleadingStage = x.LKPleadingStage == null ? null : new PleadingStageDto
                    {
                        Id = x.LKPleadingStage.Id,
                        NameAr = x.LKPleadingStage.NameAr,
                        NameEn = x.LKPleadingStage.NameEn
                    },
                    LKCaseStatus = x.LkCaseStatus == null ? null : new LkCaseStatusDto
                    {
                        Id = x.LkCaseStatus.Id,
                        NameAr = x.LkCaseStatus.NameAr,
                        NameEn = x.LkCaseStatus.NameEn
                    }
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (caseStageDetails == null)
            {
                return Result<GetCaseStageDetailsForTeamFormationResponse>.Error(_sharedLocalizer["NotFound"]);
            }

            return Result<GetCaseStageDetailsForTeamFormationResponse>.Success(
                new GetCaseStageDetailsForTeamFormationResponse
                {
                    CaseStageDetails = caseStageDetails
                },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
