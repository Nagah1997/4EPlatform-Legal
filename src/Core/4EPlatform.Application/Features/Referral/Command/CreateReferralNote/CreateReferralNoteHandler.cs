using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;

namespace _4EPlatform.Application.Features.Referral.Command.CreateReferralNote
{
    /// <summary>
    /// Handler for processing <see cref="CreateReferralNoteCommand"/> to insert a new referral note.
    /// </summary>
    public class CreateReferralNoteHandler : IRequestHandler<CreateReferralNoteCommand, Result<CreateReferralNoteResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        private readonly ILoginUserValidation _loginUserValidation;
        public ResponsePagination _ResponsePagination;
        private readonly ITeamMemberRefeeral teamMemberRefeeral;

        public CreateReferralNoteHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IHttpContextAccessor httpContextAccessor,
            ILoginUserValidation loginUserValidation,
            ITeamMemberRefeeral teamMemberRefeeral)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _loginUserValidation = loginUserValidation;
            _ResponsePagination = new ResponsePagination();
            this.teamMemberRefeeral = teamMemberRefeeral;
        }

        /// <summary>
        /// Handles creating a new referral note for a given case.
        /// Validates the request, ensures the case exists and the logged-in user
        /// is an active main team member, then saves the referral note in the database.
        /// </summary>
        /// <param name="request">
        /// The command containing the referral note request data.
        /// </param>
        /// <param name="cancellationToken">
        /// Token used to cancel the asynchronous operation.
        /// </param>
        /// <returns>
        /// Returns a successful result containing the created referral note ID,
        /// or an error result if validation fails.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when required dependencies such as the unit of work are null.
        /// </exception>
        public async Task<Result<CreateReferralNoteResponse>> Handle(CreateReferralNoteCommand request, CancellationToken cancellationToken)
        {
            var validation = new Validator.CreateReferralNoteValidator(_unitOfWork, _sharedLocalizer, _loginUserValidation);
            var validationResult = validation.Validate(request);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

            var ToTeamMemberId = await _unitOfWork.Repository<CaseTeamMember>()
                                                  .GetAllAsNoTracking(x => x.CaseId == request.Request.CaseId &&
                                                  x.TeamMemberType == request.Request.TeamMemberType &&
                                                  x.IsActive == true &&
                                                  x.teamMemberChangeType == TeamMemberChangeType.Main &&
                                                  x.State != State.Deleted).FirstOrDefaultAsync();
            if (ToTeamMemberId == null)
                return Result.Error(new ErrorList(new List<string> { _sharedLocalizer["TeamMemberNotFound"] }));

            var caseReferral = new CaseReferral
            {
                CaseId = request.Request.CaseId,
                Note = request.Request.Note.Trim(),
                TeamMemberType = request.Request.TeamMemberType,
                UserId = ToTeamMemberId.UserId,
                FreomTeammemberType = await teamMemberRefeeral.GetRoleForLogiinUser(request.Request.CaseId),
                MemberAction = MemberAction.Referral
            };

            await _unitOfWork.Repository<CaseReferral>().AddAsync(caseReferral);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var response = new CreateReferralNoteResponse
            {
                Id = caseReferral.Id,
            };

            return Result<CreateReferralNoteResponse>.Success(response, _sharedLocalizer["CreatedSuccessfully"]);
        }
    }
}
