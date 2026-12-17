using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.NewsPaper.Command.RejectPaper
{
    public class RejectPaperCommand : IRequest<Result<RejectPaperResponse>>
    {
        public Guid NewPaperId { get; set; }
    }
}
