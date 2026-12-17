using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.RelatedCases.Query.GetAll
{
    public class GetAllRealtedCaseRequest
    {

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? CaseNumber { get; set; }
      
    }
}
