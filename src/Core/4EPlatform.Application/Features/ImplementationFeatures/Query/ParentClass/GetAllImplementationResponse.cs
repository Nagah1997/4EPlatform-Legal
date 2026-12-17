using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.ImplementationFeatures.Query.ParentClass
{
    public class GetAllImplementationResponse
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }                        // رقم القضية / الطلب
        public string? Judgment { get; set; }                    // منطوق الحكم
        public bool? IsClaimed { get; set; }                      // صفة الديوان
        public List<CaseStatus>? CaseStatus { get; set; }               // الحالة النسبية
        public PleadingStatus? PleadingStatus { get; set; }       // حالة الترافع
        public ExecutionStatus? ExecutionStatus { get; set; }     // حالة التنفيذ
        public DateTime? LawsuitDate { get; set; }


        
       
        public string? NumberOfHours { get; set; }               // عدد الساعات

        // مرحلة الترافع الحالية
        public Guid? CurrentCaseStatusId { get; set; }           // حالة القضية (Guid)
        public string? CaseStatusEn { get; set; }        // حالة القضية 
        public string? CaseStatusAr { get; set; }




        public Guid? CurrentPleadingStageId { get; set; }        // مرحلة الترافع / التنفيذ
        public string? CurrentPleadingStageAr { get; set; }        // مرحلة الترافع / التنفيذ
        public string? CurrentPleadingStageEn { get; set; }        // مرحلة الترافع / التنفيذ


        // جهة القضية
        public Guid? CaseDirectionId { get; set; }           // جهة القضية (Guid)
        public string? CaseDirectionEn { get; set; }        // جهة القضية 
        public string? CaseDirectionAr { get; set; }


       

        // نوع الدعوي
        public Guid? LawsuitTypeId { get; set; }           // نوع الدعوي (Guid)
        public string? LawsuitTypeEn { get; set; }        // نوع الدعوي
        public string? LawsuitTypeAr { get; set; }



        // فريق العمل
        public List<LitigationTeamMemberDto> TeamMembers { get; set; } = new();
        // مدعي و مدعي عليه
        public List<AllLitigationPersonDto> CasePerson { get; set; } = new();
        public List<CurrentLitigationOwners> CurrentOwners { get; set; } = new();
    }
    public class CurrentLitigationOwners
    {
        public Guid? CurrentOwnerId { get; set; }
        public string? CurrentOwnerName { get; set; }
        public string? CurrentOwnerImg { get; set; }
        public int? CurrentOwnerType { get; set; }
    }

    public class LitigationTeamMemberDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public int Index { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }
        public int MemberWeight { get; set; }
        public bool IsActive { get; set; }
        public CaseMemberProgress CaseMemberProgress { get; set; }
    }

    public class AllLitigationPersonDto
    {
        public Guid Id { get; set; }
        public CasePersonType CasePersonType { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? IdentityNumber { get; set; }
    }
}
