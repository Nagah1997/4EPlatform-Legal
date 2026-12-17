namespace _4EPlatform.Application.Features.Masharakat.GetUserRole
{
    public record GetUserRoleQuery(Guid UserId, Guid CaseId) : IRequest<Result<GetUserRoleResponse>>;
}
