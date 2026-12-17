using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using _4EPlatform.Application.Features.pleadingFeatures.Query.ParentClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllInProgresspleading
{
    public class GetAllInProgresspleadingRequest : GetAllpleadingRequest
    {
        public Guid? LKLawsuitTypeId { get; set; } //نوع الدعوة 
        public List<Guid>? LitigantIdId { get; set; }= new (); //الخصوم 


    }
}
