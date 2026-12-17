using _4eplatform.Legal.Protos;

namespace _4EPlatform.Application.Services.LegalPermissionAction
{
    public class LegalPermission(IUnitOfWork _unitOfWork) : LegalPermissionProtoService.LegalPermissionProtoServiceBase
    {
        public async override Task<ResponseCasePermissionByCaseIdProto> GetCasePermissionByCaseId(RequestCasePermissionByCaseIdProto request, ServerCallContext context)
        {

            var hasPermission = await _unitOfWork.Repository<CasePermission>()
            .GetAllAsNoTracking(x =>
                x.CaseId == Guid.Parse(request.CaseId) &&
                x.CaseTeamMember.UserId == Guid.Parse(request.UserId) &&
                x.ActionPermissionId == Guid.Parse(request.ActionPermissionId))
            .AnyAsync();

            return new ResponseCasePermissionByCaseIdProto
            {
                HasPermission = hasPermission
            };

        }


    }


}
