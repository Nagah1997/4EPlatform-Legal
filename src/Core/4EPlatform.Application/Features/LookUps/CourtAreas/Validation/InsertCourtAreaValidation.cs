

using _4EPlatform.Domain.Models.LookUps;
using _4EPlatform_Legal_API.Controllers.v1.LookUps;

namespace _4EPlatform.Application.Features.LookUps.CourtAreaFeature.Validation
{
    public class InsertCourtAreaValidation : AbstractValidator<InsertCourtAreaCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public InsertCourtAreaValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.Dto.NameAr).NotEmpty().WithMessage(_stringLocalizer["NameArMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameArabicNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[\u0600-\u06FF\s0-9._]+$").WithMessage(_stringLocalizer["NameInArabicMustBeWrittenInArabicAAndCanContainNumbers"] ?? "Error Localizer");




            RuleFor(m => m.Dto.NameEn).NotEmpty().WithMessage(_stringLocalizer["NameEnglishMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameEnglishNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[A-Za-z\s0-9._]+$").WithMessage(_stringLocalizer["NameInEnglishMustBeWrittenInEnglishAndCanContainNumbers"] ?? "Error Localizer");

            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheCombinationOfNameArAndNameEnMustBeUnique"] ?? "Error Localizer");

            RuleFor(x => x)
               .Must(IsCourtTypeFound)
               .WithMessage(_stringLocalizer["TheCourtTypeNotFound"] ?? "Error Localizer");
        }

        private bool IsCourtTypeFound(InsertCourtAreaCommand command)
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
            var CourtType = _unitOfWork.Repository<CourtArea>().GetAllAsTracking(x =>
          (x.NameAr == command.Dto.NameAr || x.NameEn == command.Dto.NameEn)).FirstOrDefault();


            var existingCourtType = repository.GetAllAsTracking(x =>x.Id==command.Dto.LKCourtTypeId).FirstOrDefault();

            return existingCourtType != null;
        }
        private bool IsUniqueNameCombination(InsertCourtAreaCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<CourtArea>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
       

            var existingCourtArea = repository.GetAllAsTracking(x =>
         (x.NameAr == command.Dto.NameAr || x.NameEn == command.Dto.NameEn)).FirstOrDefault();

            return existingCourtArea == null;
        }




    }
}


