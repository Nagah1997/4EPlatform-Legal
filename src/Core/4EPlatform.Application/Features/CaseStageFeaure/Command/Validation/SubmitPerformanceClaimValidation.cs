using _4EPlatform.Application.Features.CaseStageFeaure.Command.ClaimPerformance;
using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation
{
    public class SubmitPerformanceClaimValidation : AbstractValidator<ClaimPerformanceCommand>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILoginUserValidation loginUserValidation;

        public SubmitPerformanceClaimValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> shareLocalizer, ILoginUserValidation loginUserValidation)
        {
            this.unitOfWork = unitOfWork;
            this.loginUserValidation = loginUserValidation;

            RuleFor(x => x.Request.CaseStageId)
                .NotEmpty()
                .WithMessage(shareLocalizer["CaseStageIdRequired"]);

            RuleFor(x => x.Request.CaseStageId)
                .MustAsync(CaseStageMustExist)
                .WithMessage(shareLocalizer["CaseStageNotFound"]);

            RuleFor(x => x.Request.CaseStageId)
                .MustAsync(UserMustHavePermission)
                .WithMessage(shareLocalizer["DontHavePermission"]);
        }

        private async Task<bool> CaseStageMustExist(Guid caseStageId, CancellationToken cancellationToken)
        {
            var caseStage = await unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x => x.Id == caseStageId)
                .FirstOrDefaultAsync(cancellationToken);

            return caseStage != null;
        }

        private async Task<bool> UserMustHavePermission(Guid caseStageId, CancellationToken cancellationToken)
        {
            var caseStage = await unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x => x.Id == caseStageId)
                .Include(x => x.Case)
                .ThenInclude(x => x.CaseTeamMembers)
                .FirstOrDefaultAsync(cancellationToken);

            if (caseStage == null) return true;

            var inTeamMemberValidation = loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(caseStage.CaseId.Value).Compile();
            var checkInTeamMember = caseStage.Case.CaseTeamMembers.Any(inTeamMemberValidation);

            if (!checkInTeamMember)
            {
                await loginUserValidation.CheckLoginUserSecretLevel(null, null, caseStage.CaseId);
            }

            return true;
        }
    }
}

