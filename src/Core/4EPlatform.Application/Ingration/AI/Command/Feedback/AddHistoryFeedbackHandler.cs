namespace _4EPlatform.Application.Ingration.AI.Command.Feedback
{
    /// <summary>
    /// Attaches a like, a dislike or a comment to an existing smart assistant history row.
    ///
    /// This handler is responsible for:
    /// - Rejecting an empty request and rows that do not exist or were not produced by the assistant.
    /// - Keeping one like or dislike per user per row: sending it again changes the earlier one.
    /// - Adding every comment as a new row, so a user can comment as many times as they like.
    ///
    /// Feedback never creates a history row of its own; it hangs off the row it is about, so the
    /// row keeps its original action and the front end reads the feedback together with it.
    ///
    /// <returns>
    /// Returns a <see cref="Result{AddHistoryFeedbackResponse}"/> with the ids of what was stored,
    /// or an Error / NotFound when the request cannot be applied.
    /// </returns>
    /// </summary>
    public class AddHistoryFeedbackHandler(
        IUnitOfWork _unitOfWork,
        IHttpContextAccessor _httpContextAccessor,
        IStringLocalizer<SharedResource> _stringLocalizer)
        : IRequestHandler<AddHistoryFeedbackCommand, Result<AddHistoryFeedbackResponse>>
    {
        public async Task<Result<AddHistoryFeedbackResponse>> Handle(
            AddHistoryFeedbackCommand command, CancellationToken cancellationToken)
        {
            var request = command.Request;
            var comment = request.Comment?.Trim();

            if (request.IsLiked is null && string.IsNullOrWhiteSpace(comment))
                return Result<AddHistoryFeedbackResponse>.Error(_stringLocalizer["FeedbackIsEmpty"]);

            var history = await _unitOfWork.Repository<History>()
                .GetAllAsNoTracking(x => x.Id == request.HistoryId)
                .FirstOrDefaultAsync(cancellationToken);

            if (history == null)
                return Result<AddHistoryFeedbackResponse>.NotFound(_stringLocalizer["NotFound"]);

            if (!history.IsFromAi)
                return Result<AddHistoryFeedbackResponse>.Error(_stringLocalizer["FeedbackOnlyForSmartHistory"]);

            var userId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            var feedbacks = _unitOfWork.Repository<CaseHistoryFeedback>();
            var response = new AddHistoryFeedbackResponse { HistoryId = request.HistoryId };

            if (request.IsLiked is not null)
            {
                var existingLike = await feedbacks
                    .GetAllAsTracking(x => x.HistoryId == request.HistoryId
                                           && x.CreatedBy == userId
                                           && x.IsLiked != null)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingLike != null)
                {
                    existingLike.IsLiked = request.IsLiked;
                    await feedbacks.UpdateAsync(existingLike);
                    response.LikeId = existingLike.Id;
                }
                else
                {
                    var like = new CaseHistoryFeedback
                    {
                        HistoryId = request.HistoryId,
                        IsLiked = request.IsLiked
                    };
                    await feedbacks.AddAsync(like);
                    response.LikeId = like.Id;
                }
            }

            if (!string.IsNullOrWhiteSpace(comment))
            {
                var commentRow = new CaseHistoryFeedback
                {
                    HistoryId = request.HistoryId,
                    Comment = comment
                };
                await feedbacks.AddAsync(commentRow);
                response.CommentId = commentRow.Id;
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<AddHistoryFeedbackResponse>.Success(response, _stringLocalizer["AddedSuccessfully"]);
        }
    }
}
