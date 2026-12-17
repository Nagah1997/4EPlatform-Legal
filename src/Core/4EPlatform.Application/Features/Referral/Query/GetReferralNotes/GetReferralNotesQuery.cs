using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.Referral.Query.GetReferralNotes
{
    public class GetReferralNotesQuery : IRequest<Result<GetReferralNotesResponse>>
    {
        public GetReferralNotesRequest Request { get; set; }

        public GetReferralNotesQuery(GetReferralNotesRequest request)
        {
            Request = request;
        }
    }
}
