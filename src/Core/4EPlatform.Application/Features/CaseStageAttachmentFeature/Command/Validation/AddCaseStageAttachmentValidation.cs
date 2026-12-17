using _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.AddCaseStageAttachment;
using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.Validation
{
    public class AddCaseStageAttachmentValidation : AbstractValidator<AddCaseStageAttachmentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoginUserValidation _loginUserValidation;

        public AddCaseStageAttachmentValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _shareLocalizer, ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = unitOfWork;
            _loginUserValidation = loginUserValidation;
        
            RuleFor(x => x.Request.CaseStageId)
                .NotEmpty().WithMessage(_shareLocalizer["CaseStageIdRequired"]);

            RuleFor(x => x.Request.Attachments)
                .NotEmpty().WithMessage(_shareLocalizer["AttachmentsRequired"]);
                //.DependentRules(() =>
                //{
                //    RuleFor(x => x.Request.Attachments)
                //        .Must(files => files.All(f => f.Length > 0))
                //        .WithMessage(_shareLocalizer["TheFileIsEmpty"])
                //        .Must(files => files.All(f => f.Length <= 20 * 1024 * 1024))
                //        .WithMessage(_shareLocalizer["FileSizeIsTooLarge"]);

                //    RuleFor(x => x.Request.Attachments)
                //        .Must(files => files.All(f =>
                //        {
                //            var ext = Path.GetExtension(f.FileName).ToLower();
                //            return new[] { ".jpg", ".jpeg", ".png", ".pdf", ".docx", ".xlsx", ".txt", ".doc" }.Contains(ext);
                //        }))
                //        .WithMessage(_shareLocalizer["FileTypeIsNotAllowed"]);
                //});

            RuleFor(x => x.Request.SourceType)
                .IsInEnum().WithMessage(_shareLocalizer["InvalidSourceType"]);

            RuleFor(x => x.Request.LkAttachmentTypeId)
                .NotEmpty().WithMessage(_shareLocalizer["AttachmentTypeIsRequired"]);

            RuleFor(x => x.Request.LkSecretLevelId)
                .NotEmpty().WithMessage(_shareLocalizer["SecretLevelRequired"]);

            RuleFor(x => x.Request.CaseStageId)
                .MustAsync(async (caseStageId, cancellation) =>
                {
                    var caseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                        .GetAllAsNoTracking(x => x.Id == caseStageId)
                        .FirstOrDefaultAsync(cancellation);
                    return caseStage != null;
                }).WithMessage(_shareLocalizer["CaseStageNotFound"]);

            RuleFor(x => x.Request.CaseStageId)
                .MustAsync(UserMustHavePermission)
                .WithMessage(_shareLocalizer["DontHavePermission"]);

            When(x => x.Request.CaseStageSessionId.HasValue, () =>
            {
                RuleFor(x => x.Request.CaseStageSessionId)
                    .MustAsync(CaseStageSessionMustExist)
                    .WithMessage(_shareLocalizer["CaseStageSessionNotFound"]);
            });
        }

        private async Task<bool> CaseStageSessionMustExist(Guid? sessionId, CancellationToken cancellationToken)
        {
            var session = await _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>()
                .GetAllAsNoTracking(x => x.Id == sessionId.Value)
                .FirstOrDefaultAsync(cancellationToken);
            return session != null;
        }

        private async Task<bool> UserMustHavePermission(Guid caseStageId, CancellationToken cancellationToken)
        {
            var caseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x => x.Id == caseStageId).Include(x => x.Case)
                .ThenInclude(x => x.CaseTeamMembers).FirstOrDefaultAsync(cancellationToken);

            if (caseStage == null) return true;

            var inTeamMemberValidation = _loginUserValidation
                .IsLoginUserInTeamMebmerAndMainAndActive(caseStage.CaseId.Value).Compile();

            var checkInTeamMember = caseStage.Case.CaseTeamMembers.Any(inTeamMemberValidation);

            if (!checkInTeamMember)
            {
                await _loginUserValidation.CheckLoginUserSecretLevel(null, null, caseStage.CaseId);
            }

            return true;
        }
    }
}
