

using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CasePermissions.Query.GetActionPermissionIds
{
    public  class GetActionPermissionIdsResponse : ResponsePagination
    {
        public List<GetActionPermissionIdsDTO> ActionPermissionIds { get; set; } = new List<GetActionPermissionIdsDTO>();
    }
}
