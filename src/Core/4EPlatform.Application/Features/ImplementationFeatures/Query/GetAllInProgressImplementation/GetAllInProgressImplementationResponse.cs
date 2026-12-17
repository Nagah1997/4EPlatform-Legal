using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming;
using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using _4EPlatform.Application.Features.ImplementationFeatures.Query.ParentClass;
using _4EPlatform.Application.Features.pleadingFeatures.Query.ParentClass;
using _4EPlatForm.Infrastrucure.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.ImplementationFeatures.Query.GetAllInProgressImplementation
{
    public class GetAllInProgressImplementationResponse : ResponsePagination
    {
        public List<GetAllInProgressLitigationDto> AllCases { get; set; } = new List<GetAllInProgressLitigationDto>();

    }
    public class GetAllInProgressLitigationDto : GetAllImplementationResponse
    {

    }
}
