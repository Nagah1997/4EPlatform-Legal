using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.EditCaseGeneralNote
{
    public class EditCaseGeneralNoteCommand : IRequest<Result<EditCaseGeneralNoteResponse>>
    {
        public EditCaseGeneralNoteRequest Request { get; set; }

        public EditCaseGeneralNoteCommand(EditCaseGeneralNoteRequest request)
        {
            Request = request;
        }
    }
}
