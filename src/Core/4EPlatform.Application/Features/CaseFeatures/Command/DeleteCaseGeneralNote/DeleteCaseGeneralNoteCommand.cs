using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.DeleteCaseGeneralNote
{
    public class DeleteCaseGeneralNoteCommand : IRequest<Result<DeleteCaseGeneralNoteResponse>>
    {
        public DeleteCaseGeneralNoteRequest Request { get; set; }

        public DeleteCaseGeneralNoteCommand(DeleteCaseGeneralNoteRequest request)
        {
            Request = request;
        }
    }
}
