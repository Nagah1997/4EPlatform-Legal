using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddDefense
{
    public class AddDefenseResponse
    {
        public List<Guid> DefenseIds { get; set; } = new List<Guid>();
    }
}
