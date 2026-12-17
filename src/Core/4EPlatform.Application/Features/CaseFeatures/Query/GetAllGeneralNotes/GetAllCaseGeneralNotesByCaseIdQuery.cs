using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllGeneralNotes
{
    public class GetAllCaseGeneralNotesByCaseIdQuery : IRequest<Result<GetAllCaseGeneralNotesByCaseIdResponse>>
    {
        public GetAllCaseGeneralNotesByCaseIdRequest Request { get; set; }

        public GetAllCaseGeneralNotesByCaseIdQuery(GetAllCaseGeneralNotesByCaseIdRequest request)
        {
            Request = request;
        }
    }
}
