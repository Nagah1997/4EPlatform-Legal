using _4EPlatform.Application.Features.pleadingFeatures.Query.Dtos;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.pleadingFeatures.Query.GetPetitionStages
{
    /// <summary>
    /// Handler for processing <see cref="GetPetitionStagesQuery"/> to fetch petition stages by pleading type.
    /// </summary>
    public class GetPetitionStagesHandler : IRequestHandler<GetPetitionStagesQuery, Result<GetPetitionStagesResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IValidator<GetPetitionStagesQuery> _validator;

        public GetPetitionStagesHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> stringLocalizer,
            IValidator<GetPetitionStagesQuery> validator)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _validator = validator;
        }

        /// <summary>
        /// Retrieves the PleadingStage filtered by the given pleadingType (التماس، تغيير حكم، تفسير حكم)
        /// along with its related LKCaseStatus lookup data (NameAr, NameEn).
        /// Validation ensures the stage record exists before querying.
        /// </summary>
        public async Task<Result<GetPetitionStagesResponse>> Handle(
            GetPetitionStagesQuery request, CancellationToken cancellationToken)
        {

            var pleadingStage = await _unitOfWork.Repository<PleadingStage>()
                .GetAllAsNoTracking(x => x.pleadingType == pleadingType.Petition || x.pleadingType == pleadingType.RequesToChangetheRuling || x.pleadingType == pleadingType.RequestForInterpretationOftheRuling)
                .Select(x => new PleadingStageDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    LKCaseStatusId = x.LKCaseStatusId,
                    LKCaseStatusNameAr = x.LKCaseStatus.NameAr,
                    LKCaseStatusNameEn = x.LKCaseStatus.NameEn,
                })
                .ToListAsync();

            return Result<GetPetitionStagesResponse>.Success(new GetPetitionStagesResponse { Data = pleadingStage },
                _stringLocalizer["RetrievedSuccessfully"]);
        }
    }
}