using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddDefense
{
    public class AddDefneseCommand : IRequest<Result<AddDefenseResponse>>
    {
        public AddDefenseRequest Request { get; set; }
        public AddDefneseCommand(AddDefenseRequest request)
        {
            Request = request;
        }
    }
}
