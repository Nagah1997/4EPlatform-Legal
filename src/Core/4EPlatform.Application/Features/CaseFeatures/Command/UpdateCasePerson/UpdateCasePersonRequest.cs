using _4EPlatform.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCasePerson
{
    public class UpdateCasePersonRequest
    {
        public Guid CaseId { get; set; }
        public bool IsClaimed { get; set; } = true;
        public List<UpdateCasePersonDto> CasePersons { get; set; } = new List<UpdateCasePersonDto>();
    }

    public class UpdateCasePersonDto
    {
        public Guid LitigantId { get; set; }
        public CasePersonType CasePersonType { get; set; }
    }
}
