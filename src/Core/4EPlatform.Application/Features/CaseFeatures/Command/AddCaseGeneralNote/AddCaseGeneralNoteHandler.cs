namespace _4EPlatform.Application.Features.CaseFeatures.Command.AddCaseGeneralNote
{
    public class AddCaseGeneralNoteHandler : IRequestHandler<AddCaseGeneralNoteCommand, Result<AddCaseGeneralNoteResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly Guid _loggedInUserId;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AddCaseGeneralNoteHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _httpContextAccessor = httpContextAccessor;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

        }
        /// <summary>
        /// Adds a general note to a legal case for the logged-in team member
        /// after validating case existence and team membership.
        /// </summary>
        public async Task<Result<AddCaseGeneralNoteResponse>> Handle(AddCaseGeneralNoteCommand request, CancellationToken cancellationToken)
        {
            var Case = await _unitOfWork.Repository<Case>().GetByIdAsync(request.Request.CaseId);

            if (Case == null)
                return Result.NotFound(_stringLocalizer["CaseNotFound"]);

            var LoginuserTeammemberType = Case.CaseTeamMembers.FirstOrDefault(x => x.UserId == _loggedInUserId)?.TeamMemberType;
            if (LoginuserTeammemberType == null)
                return Result.Error(_stringLocalizer["UserNotInCaseTeam"]);
            var caseGeneralNote = new CaseGeneralNote
            {
                CaseId = request.Request.CaseId,
                Note = request.Request.Note,
                TeamMemberType = LoginuserTeammemberType.Value,
            };

            await _unitOfWork.Repository<CaseGeneralNote>().AddAsync(caseGeneralNote);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var response = new AddCaseGeneralNoteResponse
            {
                CaseGeneralNoteId = caseGeneralNote.Id
            };
            return Result.Success<AddCaseGeneralNoteResponse>(response, _stringLocalizer["AddedSuccessfully"]);
        }
    }
}
