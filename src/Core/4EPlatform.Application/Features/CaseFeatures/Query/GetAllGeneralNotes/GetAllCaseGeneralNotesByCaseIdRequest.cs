using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllGeneralNotes
{
    public class GetAllCaseGeneralNotesByCaseIdRequest
    {
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public Guid CaseId { get; set; }
    }
}
