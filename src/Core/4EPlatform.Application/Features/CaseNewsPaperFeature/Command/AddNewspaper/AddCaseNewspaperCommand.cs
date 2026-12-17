using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaper
{
    public class AddCaseNewspaperCommand : IRequest<Result<AddNewspaperResponse>>
    {
        public AddNewspaperRequest Request { get; }
        public AddCaseNewspaperCommand(AddNewspaperRequest request )
        {
            Request = request;
        }

    }
}
