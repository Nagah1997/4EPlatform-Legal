using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.DeleteMemo
{
    public class DeleteMemoHandler : IRequestHandler<DeleteMemoCommand, Result<DeleteMemoResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        private readonly IStringLocalizer<SharedResource> _ResourceLocalizer;
        public DeleteMemoHandler(IUnitOfWork unitOfWork,
                                      IWebHostEnvironment hosting,
                                      IStringLocalizer<SharedResource> ResourceLocalizer,
                                      IHttpContextAccessor _httpContextAccessor
                                    )
        {
            _unitOfWork = unitOfWork;
            _ResourceLocalizer = ResourceLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        }
        /// <summary>
        /// Deletes a memo and its associated replies from the database.
        /// </summary>
        /// <param name="command">The command containing the identifier of the memo to be deleted.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the delete operation, along with a response object if
        /// successful.</returns>
        public async Task<Result<DeleteMemoResponse>> Handle(
            DeleteMemoCommand command,
            CancellationToken cancellationToken)
        {

            // Get the case newspaper (memo)
            var caseNewsPaper = await _unitOfWork
            .Repository<CaseNewsPaper>()
            .GetAllAsTracking(a => a.Id == command.Id)
            .Include(a => a.MainNewsPaperReplies)
            .Include(a => a.ReplyNewsPaperReplies)
            .FirstOrDefaultAsync();

            if (caseNewsPaper == null)
            {
                return Result<DeleteMemoResponse>.Error(new ErrorList(new List<string> { _ResourceLocalizer["NotFound"] }));
            }

            var result = ValidationCaseNewsPaper(caseNewsPaper);

            if (!result.IsSuccess)
                return Result.Error(new ErrorList(result.Errors.ToList()));

            caseNewsPaper.State = State.Deleted;

            foreach (var mainNewsPaperReply in caseNewsPaper.MainNewsPaperReplies)
            {
                mainNewsPaperReply.State = State.Deleted;
            }
            foreach (var replyNewsPaperReply in caseNewsPaper.ReplyNewsPaperReplies)
            {
                replyNewsPaperReply.State = State.Deleted;
            }
            await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(caseNewsPaper);
            await _unitOfWork.Repository<NewsPaperReply>().UpdateRangeAsync(caseNewsPaper.MainNewsPaperReplies);
            await _unitOfWork.Repository<NewsPaperReply>().UpdateRangeAsync(caseNewsPaper.ReplyNewsPaperReplies);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Result<DeleteMemoResponse>.Success(new DeleteMemoResponse { }, _ResourceLocalizer["DeletedSuccessfully"]);

        }

        public Result<DeleteMemoResponse> ValidationCaseNewsPaper(CaseNewsPaper caseNewsPaper)
        {

            // Validation 1: Check if CreatedBy == current user
            if (caseNewsPaper.CreatedBy != _loggedInUser)
            {
                return Result<DeleteMemoResponse>.Error(new ErrorList(new List<string> { _ResourceLocalizer["UserNotAuthorized"] }));

            }

            // Validation 2: Check if CaseNewsPaperType is one of the allowed types
            var allowedTypes = new[]
            {
                    CaseNewsPaperType.GeneralMemo,       // 2
                    CaseNewsPaperType.SufficiencyMemo,   // 3
                    CaseNewsPaperType.ReplyMemo,         // 4
                    CaseNewsPaperType.ExecutionProccessMemo, // 6
                    CaseNewsPaperType.ExecutionCourtRelpy   // 7
                };

            if (!Array.Exists(allowedTypes, t => t == caseNewsPaper.CaseNewsPaperType))
            {
                return Result<DeleteMemoResponse>.Error(new ErrorList(new List<string> { _ResourceLocalizer["Invalid memo type for deletion"] }));

            }

            // Validation 3: Check if CaseStatus == CaseStatus.UnderStudy
            if (caseNewsPaper.CaseStatus != CaseStatus.UnderStudy)
            {
                return Result<DeleteMemoResponse>.Error(new ErrorList(new List<string> { _ResourceLocalizer["Only memos with 'Under Study' status can be deleted"] }));

            }

            // Validation 4: Check if SourceType == SourceType.BOG
            if (caseNewsPaper.SourceType != SourceType.BOG)
            {
                return Result<DeleteMemoResponse>.Error(new ErrorList(new List<string> { _ResourceLocalizer["Only BOG source type memos can be deleted"] }));

            }

            return Result<DeleteMemoResponse>.Success(new DeleteMemoResponse { });
        }
    }
}
