namespace _4EPlatform.Application.Features.TransactionCaseFeater.Command.Passing
{
    public class PassingTranscationCaseCommand : IRequest<Result<PassingTranscationCaseResponse>>
    {
      
        public PassingTranscationCaseRequest Request { get; set; }

        public PassingTranscationCaseCommand(PassingTranscationCaseRequest request)
        {
            Request = request;
        }
    }
}
