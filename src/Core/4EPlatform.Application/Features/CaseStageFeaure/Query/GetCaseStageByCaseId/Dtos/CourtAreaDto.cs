using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos
{
    public class CourtAreaDto
    {
        public Guid Id { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public Guid? LKCourtTypeId { get; set; }
        public string? LKCourtTypeNameAr { get; set; }
        public string? LKCourtTypeNameEn { get; set; }

    }
}
