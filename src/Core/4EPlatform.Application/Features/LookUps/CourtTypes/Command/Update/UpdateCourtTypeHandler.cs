

using _4EPlatform.Application.Features.LookUps.CourtTypes.Validation;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Update
{
    public class UpdateCourtTypeHandler : IRequestHandler<UpdateCourtTypeCommand, Result<UpdateCourtTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;


        public UpdateCourtTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }
        /// <summary>
        /// Handles updating an existing CourtType entity.
        /// 
        /// Steps:
        /// 1. Validates the incoming request using UpdateCourtTypeValidation.
        /// 2. Retrieves the CourtType entity by Id ensuring it is not marked as Deleted.
        /// 3. Returns NotFound if the entity does not exist.
        /// 4. Maps the updated data from the request DTO to the existing entity.
        /// 5. Updates the entity in the database using the repository.
        /// 6. Saves changes and commits the transaction.
        /// 7. Returns a successful result with a confirmation message.
        /// </summary>
        public async Task<Result<UpdateCourtTypeResponse>> Handle(UpdateCourtTypeCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new UpdateCourtTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityToUpdate = _unitOfWork.Repository<CourtType>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted).FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Result<UpdateCourtTypeResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
           
            var entityMapp = _mapper.Map(request.dto, entityToUpdate);

            await _unitOfWork.Repository<CourtType>().UpdateAsync(entityMapp);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<UpdateCourtTypeResponse>.Success(
                    new UpdateCourtTypeResponse(),
                    _sharedLocalizer["UpdateSuccessfully"]);
        }

    }
    
    }

