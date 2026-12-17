using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming;
using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using _4EPlatform.Application.Features.pleadingFeatures.Query.ParentClass;
using _4EPlatForm.Infrastrucure.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllInProgresspleading
{
    public class GetAllInProgresspleadingResponse : ResponsePagination
    {
        public List<GetAllInProgresspleadingDto> AllCases { get; set; } = new List<GetAllInProgresspleadingDto>();

    }
    public class GetAllInProgresspleadingDto : GetAllpleadingResponse
    {

    }
}
