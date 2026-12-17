using _4EPlatform.Application.Features.Referral.Command.CreateReferralNote;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseModels;

namespace _4EPlatform.Application.Features.Referral.Validator
{
    public class CreateReferralNoteValidator : AbstractValidator<CreateReferralNoteCommand>
    {
        private IUnitOfWork _unitOfWork;
        private readonly ILoginUserValidation _loginUserValidation;

        public CreateReferralNoteValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer, ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = unitOfWork;
            _loginUserValidation = loginUserValidation;

            RuleFor(x => x.Request.CaseId)
                .NotEmpty().WithMessage(_sharedLocalizer["CaseIdIsRequired"]);

            RuleFor(x => x.Request.Note)
                .NotEmpty().WithMessage(_sharedLocalizer["NoteIsRequired"])
                .MaximumLength(2000).WithMessage(_sharedLocalizer["NoteCannotExceed2000Characters"]);

            RuleFor(x => x)
                .Must(CaseExists)
                .WithMessage(_sharedLocalizer["CaseNotFound"]);

            RuleFor(x => x)
                .Must(IsLoginUserInTeamMebmerAndMainAndActive)
                .WithMessage(_sharedLocalizer["CantAccess"]);

        }

        public bool CaseExists(CreateReferralNoteCommand command)
        {
            var entity = _unitOfWork.Repository<Case>().GetAllAsTracking(x => x.Id == command.Request.CaseId).Any();
            return entity;
        }
        public bool IsLoginUserInTeamMebmerAndMainAndActive(CreateReferralNoteCommand command)
        {
            var entity = _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsTracking(_loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(command.Request.CaseId)).Any();

            return entity; 
        }

      
    }
}
