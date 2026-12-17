using _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.DeleteCaseStageAttachment;
using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.Validation
{
    public class DeleteCaseStageAttachmentValidation : AbstractValidator<DeleteCaseStageAttachmentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoginUserValidation _loginUserValidation;
        public DeleteCaseStageAttachmentValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _shareLocalizer, ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = unitOfWork;
            _loginUserValidation = loginUserValidation;

            RuleFor(x => x.Request.AttachmentId)
                 .NotEmpty().WithMessage(_shareLocalizer["AttachmentIdRequired"]);
            RuleFor(x => x.Request.AttachmentId)
                .MustAsync(async (attachmentId, cancellation) =>
                {
                    var attachment = await _unitOfWork.Repository<CaseStageAttachment>()
                         .GetAllAsNoTracking(x => x.Id == attachmentId && x.State != State.Deleted)
                         .FirstOrDefaultAsync(cancellation);
                    return attachment != null;
                }).WithMessage(_shareLocalizer["AttachmentMustExist"]);
            RuleFor(x => x.Request.AttachmentId)
               .MustAsync(UserMustHavePermission)
               .WithMessage(_shareLocalizer["DontHavePermission"]);
        }
        private async Task<bool> UserMustHavePermission(Guid attachmentId, CancellationToken cancellationToken)
        {
            var attachment = await _unitOfWork.Repository<CaseStageAttachment>()
                .GetAllAsNoTracking(x => x.Id == attachmentId).Include(x => x.CaseStage)
                .ThenInclude(x => x.Case).ThenInclude(x => x.CaseTeamMembers)
                .FirstOrDefaultAsync(cancellationToken);

            if (attachment == null) return true;

            var inTeamMemberValidation = _loginUserValidation
                .IsLoginUserInTeamMebmerAndMainAndActive(attachment.CaseStage.CaseId.Value).Compile();
            var checkInTeamMember = attachment.CaseStage.Case.CaseTeamMembers.Any(inTeamMemberValidation);

            if (!checkInTeamMember)
            {
                await _loginUserValidation.CheckLoginUserSecretLevel(null, null, attachment.CaseStage.CaseId);
            }
            return true;
        }

    }
}
