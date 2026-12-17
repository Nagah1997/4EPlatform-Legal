

namespace _4EPlatform.Application.Features.CasePermissions.Query.GetActionPermissionIds
{
    public class GetActionPermissionIdsQuery : IRequest<Result<GetActionPermissionIdsResponse>>
    {
        public GetActionPermissionIdsRequest Request { get; set; }
        public GetActionPermissionIdsQuery(GetActionPermissionIdsRequest Requestdto)
        {
            Request = Requestdto;
        }
    }
    
    }

