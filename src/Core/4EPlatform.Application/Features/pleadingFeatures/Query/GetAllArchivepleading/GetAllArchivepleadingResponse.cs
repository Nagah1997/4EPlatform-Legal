using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using _4EPlatform.Application.Features.pleadingFeatures.Query.ParentClass;
using _4EPlatForm.Infrastrucure.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllArchivepleading
{
    public class GetAllArchivepleadingResponse : ResponsePagination
    {
        public List<GetAllArchivepleadingDto> AllCases { get; set; } = new List<GetAllArchivepleadingDto>();

    }
    public class GetAllArchivepleadingDto : GetAllpleadingResponse
    {

    }
}
