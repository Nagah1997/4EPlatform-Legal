namespace _4EPlatform.Application.Features.CaseFeatures.Command.EditCaseGeneralNote
{
    public class EditCaseGeneralNoteHandler : IRequestHandler<EditCaseGeneralNoteCommand, Result<EditCaseGeneralNoteResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> stringLocalizer;
        private readonly Guid _loggedIn;

        public EditCaseGeneralNoteHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, IHttpContextAccessor httpContext)
        {
            this.unitOfWork = unitOfWork;
            this.stringLocalizer = stringLocalizer;
            _loggedIn = LoggedInUserProvider.GetLoggedInUserId(httpContext);
        }
        /// <summary>
        /// Updates the content and team member type of an existing case general note,
        /// ensuring that the caller is the author of the note.
        /// </summary>
        public async Task<Result<EditCaseGeneralNoteResponse>> Handle(EditCaseGeneralNoteCommand request, CancellationToken cancellationToken)
        {
            var Note = await unitOfWork.Repository<CaseGeneralNote>().GetAllAsTracking(x => x.Id == request.Request.NoteId).FirstOrDefaultAsync();

            if (Note == null)
                return Result<EditCaseGeneralNoteResponse>.NotFound(stringLocalizer["CaseGeneralNoteNotFound"]);

            if (Note.CreatedBy != _loggedIn)
                return Result<EditCaseGeneralNoteResponse>.Forbidden(stringLocalizer["NotAuthorizedToEditCaseGeneralNote"]);

            Note.Note = request.Request.Note;
            Note.TeamMemberType = request.Request.TeamMemberType;

            await unitOfWork.Repository<CaseGeneralNote>().UpdateAsync(Note);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitAsync();

            return Result.Success<EditCaseGeneralNoteResponse>(new EditCaseGeneralNoteResponse(), stringLocalizer["UpdatedSuccessfully"]);

        }
    }
}
