using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.AddCaseGeneralNote
{
    public class AddCaseGeneralNoteCommand : IRequest<Result<AddCaseGeneralNoteResponse>>
    {
        public AddCaseGeneralNoteRequest Request { get; set; }

        public AddCaseGeneralNoteCommand(AddCaseGeneralNoteRequest request)
        {
            Request = request;
        }
    }
}
