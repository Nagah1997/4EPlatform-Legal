using _4EPlatform.Application.Features.CaseStageFeaure.Command.DeleteCaseSatge;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation
{
    public class DeleteCaseStageValidation : AbstractValidator<DeleteCaseStageCommand>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILoginUserValidation loginUserValidation;

        public DeleteCaseStageValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _shareLocalizer, ILoginUserValidation loginUserValidation)
        {
            this.unitOfWork = unitOfWork;
            this.loginUserValidation = loginUserValidation;

            RuleFor(x => x.Request.CaseStageId).NotEmpty().WithMessage(_shareLocalizer["CaseStageIdRequired"]);
            RuleFor(x => x.Request.Reason).NotEmpty().WithMessage(_shareLocalizer["ReasonIsRequired"]);

            RuleFor(x => x.Request.CaseStageId)
                .MustAsync(CaseStageMustExist)
                .WithMessage(_shareLocalizer["CaseStageNotFound"]);

            RuleFor(x => x.Request.CaseStageId)
                .MustAsync(UserMustHavePermission)
                .WithMessage(_shareLocalizer["DontHavePermission"]);
            RuleFor(x => x.Request.CaseStageId)
                .MustAsync(MustBeInProgress)
                .WithMessage(_shareLocalizer["CaseStageMustBeInProgress"]);

            RuleFor(x => x.Request.CaseStageId)
                .MustAsync(MustNotHaveNewsPapers)
                .WithMessage(_shareLocalizer["CaseStageHasNewsPapers"]);

            RuleFor(x => x.Request.CaseStageId)
                .MustAsync(MustNotHaveAttachments)
                .WithMessage(_shareLocalizer["CaseStageHasAttachments"]);

            RuleFor(x => x.Request.CaseStageId)
                .MustAsync(MustNotHaveSessions)
                .WithMessage(_shareLocalizer["CaseStageHasSessions"]);
        }
        private async Task<bool> MustNotHaveNewsPapers(Guid caseStageId, CancellationToken cancellationToken)
        {
            var hasNewsPapers = await unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(x => x.CaseStageId == caseStageId && x.State == 0)
                .AnyAsync(cancellationToken);
            return !hasNewsPapers;
        }

        private async Task<bool> MustNotHaveAttachments(Guid caseStageId, CancellationToken cancellationToken)
        {
            var hasAttachments = await unitOfWork.Repository<CaseStageAttachment>()
                .GetAllAsNoTracking(x => x.CaseStageId == caseStageId && x.State == 0)
                .AnyAsync(cancellationToken);
            return !hasAttachments;
        }

        private async Task<bool> MustNotHaveSessions(Guid caseStageId, CancellationToken cancellationToken)
        {
            var hasSessions = await unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>()
                .GetAllAsNoTracking(x => x.CaseStageId == caseStageId && x.State == 0)
                .AnyAsync(cancellationToken);
            return !hasSessions;
        }
        private async Task<bool> CaseStageMustExist(Guid caseStageId, CancellationToken cancellationToken)
        {
            var caseStage = await unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x => x.Id == caseStageId)
                .FirstOrDefaultAsync(cancellationToken);

            return caseStage != null;
        }

        private async Task<bool> MustBeInProgress(Guid caseStageId, CancellationToken cancellationToken)
        {
            var caseStage = await unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x => x.Id == caseStageId && x.CaseStageStatus == CaseStageStatus.Inprogress)
                .FirstOrDefaultAsync(cancellationToken);
            return caseStage != null;
        }
        private async Task<bool> UserMustHavePermission(Guid caseStageId, CancellationToken cancellationToken)
        {
            var caseStage = await unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x => x.Id == caseStageId).Include(x => x.Case)
                .ThenInclude(x => x.CaseTeamMembers).FirstOrDefaultAsync(cancellationToken);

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
