using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using _4EPlatform.Application.Features.ImplementationFeatures.Query.ParentClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.ImplementationFeatures.Query.GetAllArchiveImplementation
{
    public class GetAllArchiveImplementationRequest : GetAllImplementationRequest
    {
        public Guid? LKLawsuitTypeId { get; set; } //نوع الدعوة 
        public List<Guid>? LitigantIdId { get; set; } = new(); //الخصوم 
    }
}
