using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CasePermissionFeature.Command.UpdateCasePermissionForTeamMember
{
    /// <summary>
    /// Handler for processing UpdateCasePermissionForTeamMemberCommand requests.
    /// Validates user authorization, fetches the team member and their current permissions,
    /// deletes all old permissions, and adds the new set of permissions provided.
    /// </summary>
    public class UpdateCasePermissionForTeamMemberHandler : IRequestHandler<UpdateCasePermissionForTeamMemberCommand, Result<UpdateCasePermissionForTeamMemberResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation loginUserValidation;

        /// <summary>
        /// Initializes a new instance of the UpdateCasePermissionForTeamMemberHandler class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for database operations</param>
        /// <param name="sharedLocalizer">The string localizer for internationalization</param>
        /// <param name="loginUserValidation">The login user validation service</param>
        public UpdateCasePermissionForTeamMemberHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            this.loginUserValidation = loginUserValidation;
        }

        public async Task<Result<UpdateCasePermissionForTeamMemberResponse>> Handle(UpdateCasePermissionForTeamMemberCommand request, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<CaseTeamMember>();
            var permissionRepo = _unitOfWork.Repository<CasePermission>();

            var IsLoginUserInTeamMebmerAndMainAndActive = repo.GetAllNoTracking()
               .Any(loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request.CaseId));
            if (!IsLoginUserInTeamMebmerAndMainAndActive) return Result.Error("YouAreNotAuthorizedToPerformThisAction");

            // Fetch the team member and their current permissions
            var member = await repo.GetAllAsTracking(x => x.Id == request.Request.CaseTeamMemberId && x.CaseId == request.CaseId)
                .Include(x => x.CasePermissions)
                .FirstOrDefaultAsync(cancellationToken);

            if (member == null)
            {
                return Result.Error(_sharedLocalizer["NotFoundActiveMember"]);
            }

            // Delete all old permissions
            if (member.CasePermissions != null && member.CasePermissions.Any())
            {
                await permissionRepo.RemoveRange(member.CasePermissions.ToList());
            }

            // Add new permissions
            if (request.Request.ActionPermissionIds != null && request.Request.ActionPermissionIds.Any())
            {
                var newPermissions = request.Request.ActionPermissionIds.Select(pId => new CasePermission
                {
                    Id = Guid.NewGuid(),
                    CaseId = request.CaseId,
                    CaseTeamMemberId = member.Id,
                    ActionPermissionId = pId
                }).ToList();

                await permissionRepo.AddRangeAsync(newPermissions);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<UpdateCasePermissionForTeamMemberResponse>.Success(new UpdateCasePermissionForTeamMemberResponse(), _sharedLocalizer["UpdateSuccessfully"]);
        }
    }
}
