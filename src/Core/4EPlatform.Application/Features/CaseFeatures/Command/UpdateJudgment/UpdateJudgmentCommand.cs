using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateJudgment
{
    public class UpdateJudgmentCommand : IRequest<Result<UpdateJudgmentResponse>>
    {
        public UpdateJudgmentRequest Request { get; set; }

        public UpdateJudgmentCommand(UpdateJudgmentRequest request)
        {
            Request = request;
        }
    }
}
