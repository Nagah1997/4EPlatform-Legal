using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaperForRival
{
    public class AddNewspaperForRivalCommand : IRequest<Result<AddNewspaperForRivalResponse>>
    {
        public AddNewspaperForRivalRequest Request { get; set; }
        public AddNewspaperForRivalCommand(AddNewspaperForRivalRequest request)
        {
            Request = request;
        }
    }
}
