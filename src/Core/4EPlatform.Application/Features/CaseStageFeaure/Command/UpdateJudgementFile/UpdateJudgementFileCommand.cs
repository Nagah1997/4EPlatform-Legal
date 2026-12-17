using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.UpdateJudgementFile
{
    public class UpdateJudgementFileCommand : IRequest<Result<UpdateJudgementFileResponse>>
    {
        public UpdateJudgementFileRequest Request { get; set; }

        public UpdateJudgementFileCommand(UpdateJudgementFileRequest request)
        {
            Request = request;
        }
    }
}
