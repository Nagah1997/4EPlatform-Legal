using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddDefense
{
    public class AddDefenseRequest
    {
        public List<DefenseDto> defenses { get; set; } = new List<DefenseDto>();
        public Guid CaseNewspaperId { get; set; }
    }

    public class DefenseDto
    {
        public Guid? DefenseId { get; set; }
        [ScriptEditor]
        public string? DefenseText { get; set; }
        public Guid? DefenseTypeId { get; set; }
        public Guid? JudicialPhaseId { get; set; }
    }
}
