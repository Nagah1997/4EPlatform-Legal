using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetGeneralNoteById
{
    public class GetCaseGeneralNoteByIdResponse
    {
        public Guid NoteId { get; set; }
        public string Note { get; set; }
        public TeamMemberType TeamMemberType { get; set; }  
        public string CreatedBy { get; set; }
        public string ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
