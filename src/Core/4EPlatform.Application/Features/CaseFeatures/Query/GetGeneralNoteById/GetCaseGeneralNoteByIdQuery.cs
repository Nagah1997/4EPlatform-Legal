using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetGeneralNoteById
{
    public class GetCaseGeneralNoteByIdQuery : IRequest<Result<GetCaseGeneralNoteByIdResponse>>
    {
        public GetCaseGeneralNoteByIdRequest Request { get; set; }
        public GetCaseGeneralNoteByIdQuery(GetCaseGeneralNoteByIdRequest request)
        {
            Request = request;
        }
    }
}
