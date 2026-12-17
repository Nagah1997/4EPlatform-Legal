using _4EPlatform.Application.Features.NewsPaper.Query.GetRivalNewsPapers;
using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeatures.Query.Validation
{
    public class GetRivalNewsPapersValidation : AbstractValidator<GetRivalNewsPapersQuery>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILoginUserValidation loginUserValidation;

        public GetRivalNewsPapersValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer, ILoginUserValidation loginUserValidation)
        {
            this.unitOfWork = unitOfWork;
            this.loginUserValidation = loginUserValidation;

            RuleFor(x => x.Request.CaseStageId).NotEmpty()
                .WithMessage(_sharedLocalizer["CaseStageIdRequired"])
                .DependentRules(() =>
                {
                    RuleFor(x => x.Request.CaseStageId)
                        .MustAsync(CaseStageMustExist)
                        .WithMessage(_sharedLocalizer["CaseStageNotFound"])
                        .DependentRules(() =>
                        {
                            RuleFor(x => x.Request.CaseStageId)
                                .MustAsync(UserMustHavePermission)
                                .WithMessage(_sharedLocalizer["DontHavePermission"]);
                        });
                });
        }

        private async Task<bool> CaseStageMustExist(Guid caseStageId, CancellationToken cancellationToken)
        {
            var caseStage = await unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x => x.Id == caseStageId).FirstOrDefaultAsync(cancellationToken);

            return caseStage != null;
        }

        private async Task<bool> UserMustHavePermission(Guid caseStageId, CancellationToken cancellationToken)
        {
            var caseStage = await unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x => x.Id == caseStageId).Include(x => x.Case)
                .ThenInclude(x => x.CaseTeamMembers).FirstOrDefaultAsync(cancellationToken);

            if (caseStage == null) return true;

            var inTeamMemberValidation = loginUserValidation
                .IsLoginUserInTeamMebmerAndMainAndActive(caseStage.CaseId.Value).Compile();

            var checkInTeamMember = caseStage.Case.CaseTeamMembers.Any(inTeamMemberValidation);

            if (!checkInTeamMember)
            {
                await loginUserValidation.CheckLoginUserSecretLevel(null, null, caseStage.CaseId);
            }

            return true;
        }
    }
}