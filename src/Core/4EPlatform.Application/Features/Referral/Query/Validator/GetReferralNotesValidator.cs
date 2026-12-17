using _4EPlatform.Application.Features.Referral.Query.GetReferralNotes;
using _4EPlatform.Domain.Models.CaseModels;

namespace _4EPlatform.Application.Features.Referral.Query.Validator
{
    public class GetReferralNotesValidator : AbstractValidator<GetReferralNotesQuery>
    {
        private IUnitOfWork _unitOfWork;

        public GetReferralNotesValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Request.CaseId)
                .NotEmpty().WithMessage(_sharedLocalizer["CaseIdIsRequired"]);

            RuleFor(x => x)
                .Must(CaseExists)
                .WithMessage(_sharedLocalizer["CaseNotFound"]);
        }

        public bool CaseExists(GetReferralNotesQuery query)
        {
            var entity = _unitOfWork.Repository<Case>().GetAllAsTracking(x => x.Id == query.Request.CaseId ).Any();

            return entity;
        }
    }
}
