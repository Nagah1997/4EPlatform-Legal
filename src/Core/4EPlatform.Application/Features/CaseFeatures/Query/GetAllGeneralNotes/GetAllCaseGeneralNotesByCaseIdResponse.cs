using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllGeneralNotes
{
    public class GetAllCaseGeneralNotesByCaseIdResponse : ResponsePagination
    {
        public List<CaseGeneralNoteDto> CaseGeneralNotes { get; set; }
    }

    public class CaseGeneralNoteDto
    {
        public Guid Id { get; set; }
        public string Note { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string ImageUrl { get; set; }
        public TeamMemberType TeamMemberType { get; set; }

    }
}
