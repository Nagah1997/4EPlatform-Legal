using _4EPlatform.Application.Validators.Litigants.CreateLitigant;
using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.Litigants.CreateLitigant.Command
{
    public class CreateLitigantHandler : IRequestHandler<CreateLitigantCommand, Result<CreateLitigantResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;

        public CreateLitigantHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IHttpContextAccessor _httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Creates a new litigant record in the system, validating uniqueness and required fields before persisting.
        /// </summary>
        public async Task<Result<CreateLitigantResponse>> Handle(CreateLitigantCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateLitigantValidator(_unitOfWork, _sharedLocalizer);
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<CreateLitigantResponse>.Error(new ErrorList(errors));
            }
            var litigant = new Litigant
            {
                Id = Guid.NewGuid(),
                Name = request.Request.Name,
                PhoneNumber = request.Request.PhoneNumber,
                IdentityNumber = request.Request.IdentityNumber,
                LKIdentityTypeId = request.Request.LKIdentityTypeId,
                Template = request.Request.Template
            };

            await _unitOfWork.Repository<Litigant>().AddAsync(litigant);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var response = new CreateLitigantResponse
            {
                LitigantDto = new LitigantResponseDto
                {
                    Id = litigant.Id,
                    Name = litigant.Name,
                    PhoneNumber = litigant.PhoneNumber,
                    IdentityNumber = litigant.IdentityNumber,
                    LKIdentityTypeId = litigant.LKIdentityTypeId,
                    Template = litigant.Template,
                    CreatedOn = litigant.CreatedOn
                }
            };

            return Result<CreateLitigantResponse>.Success(response, _sharedLocalizer["CreatedSuccessfully"]);
        }
    }
}
