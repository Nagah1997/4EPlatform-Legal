namespace _4EPlatform.Application.Features.TransactionCaseFeater.Command.Draft
{
    public class DraftTranscationCaseCommand : IRequest<Result<DraftTranscationCaseResponse>>
    {
        public DraftTranscationCaseRequest Request { get; set; }

        public DraftTranscationCaseCommand(DraftTranscationCaseRequest request)
        {
            Request = request;
        }
    }
}
