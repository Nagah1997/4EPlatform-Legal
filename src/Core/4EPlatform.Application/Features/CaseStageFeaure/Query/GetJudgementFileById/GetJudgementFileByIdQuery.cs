using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetJudgementFileById
{
    public class GetJudgementFileByIdQuery : IRequest<Result<GetJudgementFileByIdResponse>>
    {
        public GetJudgementFileByIdRequest Request { get; set; }

        public GetJudgementFileByIdQuery(GetJudgementFileByIdRequest request)
        {
            Request = request;
        }
    }
}
