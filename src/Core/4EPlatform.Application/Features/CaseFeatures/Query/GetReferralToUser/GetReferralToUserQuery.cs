using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetReferralToUser
{
    public class GetReferralToUserQuery : IRequest<Result<GetReferralToUserResponse>>
    {
        public GetReferralToUserRequest Request { get; set; }

        public GetReferralToUserQuery(GetReferralToUserRequest request)
        {
            Request = request;
        }
    }
}
