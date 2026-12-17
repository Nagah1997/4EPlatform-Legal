namespace _4EPlatform.Application.Ingration.AI.Command.Feedback
{
    public class AddHistoryFeedbackCommand : IRequest<Result<AddHistoryFeedbackResponse>>
    {
        public AddHistoryFeedbackRequest Request { get; }

        public AddHistoryFeedbackCommand(AddHistoryFeedbackRequest request)
        {
            Request = request;
        }
    }
}
