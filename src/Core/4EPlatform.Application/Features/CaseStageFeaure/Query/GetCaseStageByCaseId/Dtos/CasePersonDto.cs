using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos
{
    public class CasePersonDto
    {
        public CasePersonType CasePersonType { get; set; }
        public string Name { get; set; }
        public string? PhoneNumber { get; set; }
        public Guid? LKIdentityTypeId { get; set; }
        public string? IdentityNumber { get; set; }
        public string? Template { get; set; }
    }
}
