using _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Update;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Validation
{
    public class UpdateCourtTypeValidation : AbstractValidator<UpdateCourtTypeCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCourtTypeValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.dto.NameAr).NotEmpty().WithMessage(_stringLocalizer["NameArMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameArabicNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[\u0600-\u06FF\s0-9._]+$").WithMessage(_stringLocalizer["NameInArabicMustBeWrittenInArabicAAndCanContainNumbers"] ?? "Error Localizer");




            RuleFor(m => m.dto.NameEn).NotEmpty().WithMessage(_stringLocalizer["NameEnglishMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameEnglishNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[A-Za-z\s0-9._]+$").WithMessage(_stringLocalizer["NameInEnglishMustBeWrittenInEnglishAndCanContainNumbers"] ?? "Error Localizer");

            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheCombinationOfNameArAndNameEnMustBeUnique"] ?? "Error Localizer");


            RuleFor(x => x)
             .Must(IsLKCaseDirectionFound)
             .WithMessage(_stringLocalizer["TheLKCaseDirectionNotFound"] ?? "Error Localizer");
        }




        private bool IsLKCaseDirectionFound(UpdateCourtTypeCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<Domain.Models.LookUps.CaseDirection>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }



            var existingCourtType = repository.GetAllAsTracking(x => x.Id == command.dto.LKCaseDirectionId).FirstOrDefault();

            return existingCourtType != null;
        }




        private bool IsUniqueNameCombination(UpdateCourtTypeCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<CourtType>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingEntity = repository.GetAllAsTracking(x =>
        (x.NameAr == command.dto.NameAr || x.NameEn == command.dto.NameEn) && x.Id != command.Id).FirstOrDefault();

            return existingEntity == null;
        }


    }

}

