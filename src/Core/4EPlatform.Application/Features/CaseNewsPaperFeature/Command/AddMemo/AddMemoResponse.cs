using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddMemo
{
    public class AddMemoResponse
    {
        public List<Guid> MemosIds { get; set; } = new List<Guid>();
    }
}
