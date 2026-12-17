using _4EPlatform.Application.Features.LookUps.CourtAreaFeature;
using _4EPlatform.Application.Features.LookUps.CourtAreaFeature.Validation;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform_Legal_API.Controllers.v1.LookUps
{
    public class InsertCourtAreaHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer,
        IMapper _mapper)
        : IRequestHandler<InsertCourtAreaCommand, Result<InsertCourtAreaResponse>>
    {

        /// <summary>
        /// Insert a Court Area For Court Type.
        /// The result should be filtered ID To retrive inserted court area.
        /// Make Validation (InsertCourtAreaValidation) to check:
        /// 1- NameAr should write in arab 
        /// 2-NameEn .should write in English
        /// 3-Must Be unique in DataBase
        /// 4-Must CourtType find to add on It CourtArea
        /// </summary>
        public async Task<Result<InsertCourtAreaResponse>> Handle(InsertCourtAreaCommand request, CancellationToken cancellationToken)
        {
            var validator = new InsertCourtAreaValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);

            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var entityMapping = _mapper.Map<CourtArea>(request.Dto);

            await _unitOfWork.Repository<CourtArea>().AddAsync(entityMapping);

            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            return Result<InsertCourtAreaResponse>.Success(
                   new InsertCourtAreaResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }
    
    }

