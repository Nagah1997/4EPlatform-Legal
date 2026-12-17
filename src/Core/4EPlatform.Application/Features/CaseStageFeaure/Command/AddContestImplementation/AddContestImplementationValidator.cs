

using Azure.Core;
using MediatR;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddContestImplementation
{
    public class AddContestImplementationValidator : AbstractValidator<AddContestImplementationRequest>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public AddContestImplementationValidator(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork unitOfWork)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;

            RuleFor(s => s)
              .Must(s =>
              {
                  var entity = _unitOfWork.Repository<Domain.Models.CaseModels.Case>().GetAllAsTracking(x => x.Id == s.CaseId).FirstOrDefault();

                  return entity != null;

              }).WithMessage(_stringLocalizer["CaseNotFound"]);
        //       .Must(s =>
        //       {
        //           var pleadingType = s.SourceType == SourceType.BOG
        //           ? Domain.pleadingType.RequestToContestImplementation
        //           : Domain.pleadingType.Elementary;
        //           var entity = _unitOfWork.Repository<Domain.Models.LookUps.PleadingStage>().GetAllAsNoTracking(x => x.pleadingType == pleadingType).FirstOrDefault();

        //           return entity != null;

        //       }).WithMessage(_stringLocalizer["PleadingStageNotFound"]);
        }
    }
}
