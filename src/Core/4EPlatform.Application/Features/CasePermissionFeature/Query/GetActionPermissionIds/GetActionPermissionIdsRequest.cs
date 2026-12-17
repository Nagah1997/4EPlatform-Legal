
namespace _4EPlatform.Application.Features.CasePermissions.Query.GetActionPermissionIds
{
    public class GetActionPermissionIdsRequest
    {
        public Guid CaseId { get; set; }
        public Guid CaseTeamMemberId { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
