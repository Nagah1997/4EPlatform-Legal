using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.EditCaseGeneralNote
{
    public class EditCaseGeneralNoteRequest
    {
        public Guid NoteId { get; set; }
        public string Note { get; set; }
        public TeamMemberType TeamMemberType { get; set; }
    }
}
