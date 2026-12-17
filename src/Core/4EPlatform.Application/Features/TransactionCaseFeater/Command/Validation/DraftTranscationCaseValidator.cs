

using _4EPlatform.Application.Features.TransactionCaseFeater.Command.Draft;
using FluentValidation;

namespace _4EPlatform.Application.Features.TransactionCaseFeater.Command.Validation
{
    public class DraftTranscationCaseValidator : AbstractValidator<DraftTranscationCaseRequest>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public DraftTranscationCaseValidator(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork unitOfWork)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;

            RuleFor(s => s)
               .Must(s =>
               {
                   var entity = _unitOfWork.Repository<Domain.Models.LookUps.LkCaseStatus>().GetAllAsNoTracking(x => x.Id == s.LKCaseStatusId).FirstOrDefault();

                   return entity != null;

               }).WithMessage(_stringLocalizer["LkCaseStatusNotFound"])
               .Must(s =>
               {
                   var entity = _unitOfWork.Repository<Domain.Models.LookUps.PleadingStage>().GetAllAsNoTracking(x => x.Id == s.LKPleadingStageId).FirstOrDefault();

                   return entity != null;

               }).WithMessage(_stringLocalizer["LKPleadingStageIdNotFound"]);
        }
    }
}
