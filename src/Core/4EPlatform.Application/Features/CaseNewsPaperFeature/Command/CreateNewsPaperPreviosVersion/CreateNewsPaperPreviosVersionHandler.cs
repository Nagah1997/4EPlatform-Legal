using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperPreviosVersion
{
    public class CreateNewsPaperPreviosVersionHandler : IRequestHandler<CreateNewsPaperPreviosVersionCommand, Result<CreateNewsPaperPreviosVersionResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _ResourceLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly IUserClient _userClient;
        private readonly ILookupClient _lookUpsServiceProto;
        private readonly IValidateUserLevelSecret _validateUserLevelSecret;
        private readonly ILoginUserValidation loginUserValidation;

        public CreateNewsPaperPreviosVersionHandler(IUnitOfWork unitOfWork,
                                       IWebHostEnvironment hosting,
                                       IStringLocalizer<SharedResource> ResourceLocalizer,
                                       IMapper mapper,
                                       IHttpContextAccessor _httpContextAccessor,
                                       IUserClient userClient,
                                       ILookupClient lookUpsServiceProto,
                                       IValidateUserLevelSecret validateUserLevelSecret,
                                       ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _ResourceLocalizer = ResourceLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _userClient = userClient;
            _lookUpsServiceProto = lookUpsServiceProto;
            _validateUserLevelSecret = validateUserLevelSecret;
            this.loginUserValidation = loginUserValidation;
        }

        /// <summary>
        /// Creates a new version of an existing case newspaper by archiving the previous version and inserting the updated one.
        /// </summary>
        public async Task<Result<CreateNewsPaperPreviosVersionResponse>> Handle(CreateNewsPaperPreviosVersionCommand request, CancellationToken cancellationToken)
        {

            var validation = new CreateNewsPaperPreviosVersionDtoValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(request._createNewsPaperCommentsRequest.Dto);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            
            var NewsPaper = await _unitOfWork.Repository<CaseNewsPaper>()
                                                        .GetAllAsTracking(a => a.Id == request._createNewsPaperCommentsRequest.Dto.NewsPaperId)
                                                            .Include(x => x.Case)
                                                            .ThenInclude(x => x.CaseTeamMembers)
                                                        .FirstOrDefaultAsync();

            if(NewsPaper == null)
            {
                return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["NotFound"] }));

            }
            if (!NewsPaper.Case.CaseTeamMembers.Any(t => t.UserId == _loggedInUser))
                return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["UserNotAuthorized"] }));

            var PreviosVersion = new CaseNewsPaperComment
            {
                Comment = request._createNewsPaperCommentsRequest.Dto.Comment,
                CaseNewsPaperId = request._createNewsPaperCommentsRequest.Dto.NewsPaperId,
                CommentType = CommentType.PreviosVersion,
                CommentPreviosType = CommentPreviosType.Manual,
                name = request._createNewsPaperCommentsRequest.Dto.name
            };


            await _unitOfWork.Repository<CaseNewsPaperComment>().AddAsync(PreviosVersion);

            NewsPaper.Description = request._createNewsPaperCommentsRequest.Dto.Comment;
            await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(NewsPaper);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();



            return Result<CreateNewsPaperPreviosVersionResponse>.Success(new CreateNewsPaperPreviosVersionResponse { }, _ResourceLocalizer["CreatedSuccessfully"]);
        }
    }
}
