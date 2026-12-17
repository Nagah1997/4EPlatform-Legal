using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddMemo
{
    public class AddMemoCommand : IRequest<Result<AddMemoResponse>>
    {
        public AddMemoRequest Request { get; }
        public AddMemoCommand(AddMemoRequest request)
        {
            Request = request;
        }

    }
}
