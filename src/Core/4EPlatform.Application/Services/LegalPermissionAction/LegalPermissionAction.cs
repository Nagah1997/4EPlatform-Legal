namespace _4EPlatform.Application.Services.LegalPermissionAction
{
    public class LegalPermissionAction(
    IUnitOfWork _unitOfWork)
    : LegalPermissionActionService.LegalPermissionActionServiceBase
    {
        public override async Task<GetActionsByCaseIdResponse> GetActionsByCaseId(GetActionsByCaseIdRequest request, ServerCallContext context)
        {
            var permissionsActionIds = await _unitOfWork.Repository<CasePermission>()
            .GetAllAsNoTracking(x => x.CaseId == Guid.Parse(request.CaseId))
            .Select(x => x.ActionPermissionId.ToString())
            .ToListAsync();

            var response = new GetActionsByCaseIdResponse();
            response.ActionId.AddRange(permissionsActionIds);

            return response;
        }

    }


}
