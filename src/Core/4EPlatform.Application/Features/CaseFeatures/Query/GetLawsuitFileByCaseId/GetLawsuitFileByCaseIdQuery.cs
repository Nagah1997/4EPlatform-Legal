using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming;
using _4EPlatform.Domain.Models.LookUps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetLawsuitFileByCaseId
{

    public class GetLawsuitFileByCaseIdQuery : IRequest<Result<GetLawsuitFileByCaseIdResponse>>
    {
        public Guid CaseId { get; set; }

        public GetLawsuitFileByCaseIdQuery(Guid caseId)
        {
            CaseId = caseId;
        }
    }
}
