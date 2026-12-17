using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using _4EPlatform.Application.Features.ImplementationFeatures.Query.ParentClass;
using _4EPlatform.Domain;
using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatForm.Infrastrucure.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.ImplementationFeatures.Query.GetAllCommingImplementation
{
    public class GetAllImplementationCommingResponse : ResponsePagination
    {
        public List<GetAllLitigationCommingDto> AllCases { get; set; } = new List<GetAllLitigationCommingDto>();
    }
    public class GetAllLitigationCommingDto : GetAllImplementationResponse
    {
                        // رقم القضية / الطلب
        //public string? SummaryOfTheLawsuit { get; set; }         // ملخص موضوع الدعوى




        //// نوع المحكمة
        //public Guid? CourtTypeId { get; set; }           // نوع المحكمة (Guid)
        //public string? CourtTypeEn { get; set; }        // نوع المحكمة 
        //public string? CourtTypeAr { get; set; }


       
    }
    
   
}
