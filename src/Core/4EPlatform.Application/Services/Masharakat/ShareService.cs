using _4EPlatform.Application.Features.Masharakat.GetCasesByIds;
using _4EPlatform.Application.Features.Masharakat.GetUserRole;
using _4EPlatform.LegalRole.Grpc;

namespace _4EPlatform.Application.Services.Masharakat
{
    public class ShareService : LegalRoleProtoServices.LegalRoleProtoServicesBase
    {
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMediator _mediator;

        public ShareService(IMediator mediator, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _mediator = mediator;
            _sharedLocalizer = sharedLocalizer;
        }

        public async override Task<GetUserLegalRoleResponse> GetUserLegalRole(GetUserLegalRoleRequest request, ServerCallContext context)
        {
            if (!Guid.TryParse(request.UserId, out var userId) || !Guid.TryParse(request.CaseId, out var caseId))
            {
                return new GetUserLegalRoleResponse
                {
                    IsSuccess = false,
                    Message = "Invalid ID format"
                };
            }

            var result = await _mediator.Send(new GetUserRoleQuery(userId, caseId));
            if (!result.IsSuccess)
            {
                return new GetUserLegalRoleResponse
                {
                    IsSuccess = false,
                    Message = result.Value.Message ?? "Unknown error",
                };
            }
            return new GetUserLegalRoleResponse
            {
                IsSuccess = true,
                IsEnrolled = result.Value.IsEnrolled,
                CurrentUserRole = (LegalUserRole)(int)result.Value.CurrentUserRole,
                StudySupervisorId = result.Value.SuperVisorId ?? string.Empty,
                StudyHeadOfOfficeId = result.Value.HeadOfOfficeId ?? string.Empty,
                Message = _sharedLocalizer["RetrievedSuccessfully"],
            };
        }

        public async override Task<ResponseGetLegalForShares> GetLegalForShares(RequestLegalForShares request, ServerCallContext context)
        {
            if (request.LegalIds is null || request.LegalIds.Count == 0)
                return new ResponseGetLegalForShares { Legals = { } };

            var ids = request.LegalIds
                .Select(a => Guid.TryParse(a, out var guid) ? guid : (Guid?)null)
                .Where(g => g.HasValue)
                .Select(g => g!.Value)
                .ToList();

            var result = await _mediator.Send(new GetCasesByIdsQuery { Ids = ids });

            if (!result.IsSuccess)
                return new ResponseGetLegalForShares { Legals = { } };

            return new ResponseGetLegalForShares
            {
                Legals =
                {
                    result.Value.Select(a => new LegalForShares
                    {
                        Id = a.Id.ToString(),
                        TransactionNumber = a.TransactionNumber ?? string.Empty,
                        Code = a.Code,
                        CaseName = a.CaseName ?? string.Empty,
                        PleadingType = a.PleadingType,
                        LKSecertLevelId= a.LKSecertLevelId?.ToString() ?? string.Empty
                    }).ToList()
                }
            };
        }
    }
}
