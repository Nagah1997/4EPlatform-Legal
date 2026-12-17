using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeature.Query.GetCasePerson
{
    public class GetCasePersonResponse
    {
        public bool? IsClaimed { get; set; }
        public List<GetCasePersonDto> CasePersons { get; set; } = new List<GetCasePersonDto>(); 
    }
    public class GetCasePersonDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string IdentityType { get; set; }
        public string? IdentityNumber { get; set; }
        public string? Template { get; set; }
        public CasePersonType CasePersonType { get; set; }
    }
}
