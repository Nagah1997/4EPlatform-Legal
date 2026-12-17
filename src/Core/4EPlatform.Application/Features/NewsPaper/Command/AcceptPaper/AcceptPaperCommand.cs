using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.NewsPaper.Command.AcceptPaper
{
    public class AcceptPaperCommand :IRequest<Result<AcceptPaperResponse>>
    {
        public AcceptPaperRequest Request { get; set; }
    }
}
