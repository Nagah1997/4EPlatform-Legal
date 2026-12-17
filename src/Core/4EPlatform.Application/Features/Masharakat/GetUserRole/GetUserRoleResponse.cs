using _4EPlatform.LegalRole.Grpc;

namespace _4EPlatform.Application.Features.Masharakat.GetUserRole
{
    public class GetUserRoleResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public bool IsEnrolled { get; set; }
        public LegalUserRole CurrentUserRole { get; set; }
        public string? SuperVisorId { get; set; }
        public string? HeadOfOfficeId { get; set; }
    }
}
