using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.ResumptionFlow
{
    public class ResumptionFlowCommand : IRequest<Result<ResumptionFlowResponse>>
    {
        public ResumptionFlowRequest Request { get; }
        public ResumptionFlowCommand(ResumptionFlowRequest request)
        {
            Request = request;
        }

    }
}
