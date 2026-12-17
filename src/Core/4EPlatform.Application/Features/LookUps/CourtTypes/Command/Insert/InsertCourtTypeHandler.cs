using _4EPlatform.Application.Features.LookUps.CourtAreaFeature;
using _4EPlatform.Application.Features.LookUps.CourtAreaFeature.Validation;
using _4EPlatform.Application.Features.LookUps.CourtTypes.Validation;
using _4EPlatform.Domain.Models.LookUps;


namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Insert
{
    public class InsertCourtTypeHandlerpublic(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer,
        IMapper _mapper)
        : IRequestHandler<InsertCourtTypeCommand, Result<InsertCourtTypeResponse>>
    {

   
        /// <summary>
        /// Creates a new court type lookup record after validating uniqueness.
        /// </summary>
        public async Task<Result<InsertCourtTypeResponse>> Handle(InsertCourtTypeCommand request, CancellationToken cancellationToken)
        {
            var validator = new InsertCourtTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);

            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var entityMapping = _mapper.Map<CourtType>(request.Dto);

            await _unitOfWork.Repository<CourtType>().AddAsync(entityMapping);

            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            return Result<InsertCourtTypeResponse>.Success(
                   new InsertCourtTypeResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }
    
    
    }

