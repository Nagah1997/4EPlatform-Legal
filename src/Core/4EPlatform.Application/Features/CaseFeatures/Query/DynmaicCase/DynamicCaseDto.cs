namespace _4EPlatform.Application.Features.CaseFeatures.Query.DynmaicCase
{


    public class DynamicCaseDto
    {
        // Case / Appeal identifiers
        public string? CaseNumber { get; set; }                    // رقم الدعوى
        public string? AppealNumber { get; set; }                  // رقم الاستئناف
        public string? ObjectionNumber { get; set; }               // رقم الاعتراض

        // Dates
        public DateTime? LawsuitDate { get; set; }                   // تاريخ الدعوى
        public DateTime? AppealDate { get; set; }                 // تاريخ الاستئناف
        public DateTime? ObjectionDate { get; set; }              // تاريخ الاعتراض
        public DateTime? ApprovalDate { get; set; }               // تاريخ الاعتماد

        // Parties
        //public string? PlaintiffName { get; set; }                 // اسم المدعي
        //public string? PlaintiffNationalId { get; set; }           // هوية المدعي الوطنية
        //public string? DefendantName { get; set; }                 // اسم المدعى عليه
        //public string? DefendantNationalId { get; set; }           // هوية المدعى عليه الوطنية

        public List<PersonDto> CasePerson { get; set; } = new List<PersonDto>();

        // Officials / Roles
        public List<TeamMemberDto> TeamMembers { get; set; } = new List<TeamMemberDto>();


        // Courts & Circuits
        public CourtAreaDto? IssuingCircuit { get; set; }                // الدائرة مُصدرة الحكم
        public CourtAreaDto? CurrentCourt { get; set; }                  // المحكمة الحالية
        public string? JudgeName { get; set; }                  // المحكمة الحالية   رئيس

        public PleadingData? pleadingData { get; set; }                  // المحكمة مصدرة الحكم

        public string? CurrentCourtPresident { get; set; }         // رئيس المحكمة الحالية

        // Judgment texts (منطوق)
        public string? JudgmentText { get; set; }           // منطوق حكم ابتدائية

        public List<string>? AdditionalFile { get; set; }


    }

    public class TeamMemberDto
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
    public class PersonDto
    {
        public Guid Id { get; set; }
        public CasePersonType CasePersonType { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? IdentityNumber { get; set; }
    }

    public class CourtAreaDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }


    }
}
