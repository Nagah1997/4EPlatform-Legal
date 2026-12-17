

namespace _4EPlatform.Application.Features.CaseFeatures.Command.InsertCaseDetails
{
    public class InsertCaseDetailsValidator : AbstractValidator<InsertCaseDetailsRequest>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public InsertCaseDetailsValidator(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork unitOfWork)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;

            RuleFor(s => s.LawsuitDate)
           .NotEmpty()
           .WithMessage(_stringLocalizer["LawsuitDateIsRequired"]);
            RuleFor(s => s)
               .Must(s =>
               {
                   var entity = _unitOfWork.Repository<Domain.Models.LookUps.LkCaseStatus>().GetAllAsNoTracking(x => x.Id == s.LKCaseStatusId).FirstOrDefault();

                   return entity != null;

               }).WithMessage(_stringLocalizer["LkCaseStatusNotFound"])
                .Must(s =>
                {
                    var entity = _unitOfWork.Repository<Domain.Models.LookUps.CourtType>().GetAllAsNoTracking(x => x.Id == s.LKCourtTypeId).FirstOrDefault();

                    return entity != null;

                }).WithMessage(_stringLocalizer["CourtTypeNotFound"])
                 .Must(s =>
                 {
                     var entity = _unitOfWork.Repository<Domain.Models.LookUps.LawsuitType>().GetAllAsNoTracking(x => x.Id == s.LKLawsuitTypeId).FirstOrDefault();

                     return entity != null;

                 }).WithMessage(_stringLocalizer["LawsuitTypeNotFound"])
               .Must(s =>
               {
                   var entity = _unitOfWork.Repository<Domain.Models.LookUps.PleadingStage>().GetAllAsNoTracking(x => x.Id == s.LKPleadingStageId).FirstOrDefault();

                   return entity != null;

               }).WithMessage(_stringLocalizer["LKPleadingStageIdNotFound"]);
           
        }
    }
}
