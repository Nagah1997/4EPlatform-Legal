using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.Litigants.CreateLitigant.Command
{
    public class CreateLitigantCommand : IRequest<Result<CreateLitigantResponse>>
    {
        public CreateLitigantRequest Request { get; set; }

        public CreateLitigantCommand(CreateLitigantRequest request)
        {
            Request = request;
        }
    }
}
