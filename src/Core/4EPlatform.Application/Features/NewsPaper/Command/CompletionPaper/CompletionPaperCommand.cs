using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.NewsPaper.Command.CompletionPaper
{
    public class CompletionPaperCommand :IRequest<Result<CompletionPaperResponse>>
    {
        public CompletionPaperRequest Request { get; set; }
    }
}
