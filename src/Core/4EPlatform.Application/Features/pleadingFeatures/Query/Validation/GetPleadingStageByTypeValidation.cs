using _4EPlatform.Application.Features.pleadingFeatures.Query.GetPetitionStages;

namespace _4EPlatform.Application.Features.pleadingFeatures.Query.Validation
{
    public class GetPetitionStagesValidation : AbstractValidator<GetPetitionStagesQuery>
    {
        //private readonly IUnitOfWork unitOfWork;

        //public GetPetitionStagesValidation(
        //    IUnitOfWork unitOfWork,
        //    IStringLocalizer<SharedResource> _sharedLocalizer)
        //{
        //    this.unitOfWork = unitOfWork;

        //    RuleFor(x => x.Request.PleadingType)
        //        .IsInEnum()
        //        .WithMessage(_sharedLocalizer["InvalidPleadingType"]);

        //    RuleFor(x => x)
        //        .MustAsync(PleadingStageMustExist)
        //        .WithMessage(_sharedLocalizer["NotFound"]);
        //}

        //private async Task<bool> PleadingStageMustExist(
        //    GetPetitionStagesQuery query, CancellationToken cancellationToken)
        //{
        //    var pleadingStage = await unitOfWork.Repository<PleadingStage>()
        //        .GetAllAsNoTracking(x => x.pleadingType == (pleadingType)query.Request.PleadingType)
        //        .FirstOrDefaultAsync(cancellationToken);

        //    return pleadingStage != null;
        //}
    }
}