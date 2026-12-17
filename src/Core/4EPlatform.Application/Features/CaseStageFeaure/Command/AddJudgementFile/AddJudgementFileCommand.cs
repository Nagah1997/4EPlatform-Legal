using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddJudgementFile
{ 
    public class AddJudgementFileCommand : IRequest<Result<AddJudgementFileResponse>>
    {
        public AddJudgementFileRequest Request { get; set; }

        public AddJudgementFileCommand(AddJudgementFileRequest request)
        {
            Request = request;
        }
    }
}
