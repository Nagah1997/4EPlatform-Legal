using _4EPlatform.Application.Features.NotClaimed.Command.RejectClaimed;

namespace _4EPlatform.Application.Features.NotClaimed.Validation
{
    public class RejectClaimedDTOValidation : AbstractValidator<RejectClaimedRequest>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
  

        public RejectClaimedDTOValidation(IStringLocalizer<SharedResource> stringLocalizer )
        {
            _stringLocalizer = stringLocalizer;
            RuleFor(x => x.CaseStageID).NotEmpty().WithMessage(_stringLocalizer["CaseStageIdIsRequired"]);
            //RuleFor(x => x.Note).NotEmpty().WithMessage(_stringLocalizer["NoteIsRequired"]);
         
        }
    }
}
