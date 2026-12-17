using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForRival
{
    public class AddHighNewspaperForRivalCommand : IRequest<Result<AddHighNewspaperForRivalResponse>>
    {
        public AddHighNewspaperForRivalRequest Request { get; }
        public AddHighNewspaperForRivalCommand(AddHighNewspaperForRivalRequest request)
        {
            Request = request;
        }

    }
}
