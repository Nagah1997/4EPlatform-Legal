namespace _4EPlatform.Application.Features.Referral.Command.CreateReferralNote
{
    public class CreateReferralNoteCommand : IRequest<Result<CreateReferralNoteResponse>>
    {
        public CreateReferralNoteRequest Request { get; set; }

        public CreateReferralNoteCommand(CreateReferralNoteRequest request)
        {
            Request = request;
        }
    }
}
