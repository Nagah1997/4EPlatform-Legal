using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.DeleteCaseGeneralNote
{
    public class DeleteCaseGeneralNoteHandler : IRequestHandler<DeleteCaseGeneralNoteCommand, Result<DeleteCaseGeneralNoteResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IHttpContextAccessor httpContext;
        private readonly IStringLocalizer<SharedResource> stringLocalizer;
        private readonly Guid LoggedIn;

        public DeleteCaseGeneralNoteHandler(IUnitOfWork unitOfWork , IHttpContextAccessor httpContext , IStringLocalizer<SharedResource> stringLocalizer)
        {
            this.unitOfWork = unitOfWork;
            this.httpContext = httpContext;
            this.stringLocalizer = stringLocalizer;
            LoggedIn = LoggedInUserProvider.GetLoggedInUserId(httpContext);
        }
        /// <summary>
        /// Performs a soft delete on a case general note after ensuring the note exists
        /// and that the logged-in user is its creator.
        /// </summary>
        public async Task<Result<DeleteCaseGeneralNoteResponse>> Handle(DeleteCaseGeneralNoteCommand request, CancellationToken cancellationToken)
        {
            var caseGeneralNote = await unitOfWork.Repository<CaseGeneralNote>().GetAllAsTracking(x=> x.Id == request.Request.NoteId).FirstOrDefaultAsync();
           
            if (caseGeneralNote == null)
            {
                return Result<DeleteCaseGeneralNoteResponse>.NotFound(stringLocalizer["CaseGeneralNoteNotFound"]);
            }
            if (caseGeneralNote.CreatedBy != LoggedIn)
            {
                return Result<DeleteCaseGeneralNoteResponse>.Forbidden(stringLocalizer["NotAuthorizedToDeleteCaseGeneralNote"]);
            }
            caseGeneralNote.State = State.Deleted;

            await unitOfWork.Repository<CaseGeneralNote>().UpdateAsync(caseGeneralNote);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitAsync();

            return Result<DeleteCaseGeneralNoteResponse>.Success(new DeleteCaseGeneralNoteResponse() , stringLocalizer["DeletedSuccessfully"]);
        }
    }
}
