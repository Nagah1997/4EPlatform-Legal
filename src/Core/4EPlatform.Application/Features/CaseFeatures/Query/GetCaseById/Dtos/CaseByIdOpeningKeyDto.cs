using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos
{
    public class CaseByIdOpeningKeyDto
    {
        public Guid Id { get; set; }
        public string? OpeningKeyFileName { get; set; }
        public List<OpeningKeys>? OpeningKeys { get; set; } = new List<OpeningKeys>();
    }
    public class OpeningKeys
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<ClassificationsType> ClassificationsType { get; set; }
    }
}
