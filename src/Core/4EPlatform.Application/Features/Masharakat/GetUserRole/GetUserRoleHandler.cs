using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.LegalRole.Grpc;

namespace _4EPlatform.Application.Features.Masharakat.GetUserRole
{
    /// <summary>
    /// Handler for processing <see cref="GetUserRoleQuery"/> to resolve a user's role on a legal case.
    /// </summary>
    public class GetUserRoleHandler : IRequestHandler<GetUserRoleQuery, Result<GetUserRoleResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;

        public GetUserRoleHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor httpContext)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContext); ;
        }

        public async Task<Result<GetUserRoleResponse>> Handle(GetUserRoleQuery request, CancellationToken cancellationToken)
        {
            var userId = request.UserId == Guid.Empty ? _loggedInUser : request.UserId;
            var caseId = request.CaseId;
            var headOfOfficeId = Guid.Empty;

            var teamMembers = await _unitOfWork
                .Repository<CaseTeamMember>()
                .GetAllAsNoTracking(tm => tm.CaseId == caseId)
                .ToListAsync();

            if (!teamMembers.Any())
            {
                bool caseExists = await _unitOfWork.Repository<Case>().GetAllAsNoTracking(c => c.Id == caseId).AnyAsync();

                if (!caseExists)
                    return Result<GetUserRoleResponse>.Success(new GetUserRoleResponse(), _sharedLocalizer["RetrievedSuccessfully"]);
            }

            var currentUserTeamMember = teamMembers.FirstOrDefault(tm => tm.UserId == userId);
            var supervisor = teamMembers.FirstOrDefault(tm => tm.TeamMemberType == TeamMemberType.LegalSupervisor);
            var headOfOffice = teamMembers.FirstOrDefault(tm => tm.TeamMemberType == TeamMemberType.TechnicalOffice);

            if (headOfOffice != null)
                headOfOfficeId = headOfOffice.UserId.Value;

            bool isEnrolled = currentUserTeamMember != null;

            LegalUserRole currentUserRole = isEnrolled ? (LegalUserRole)currentUserTeamMember.TeamMemberType : LegalUserRole.Unspecified;


            var response = new GetUserRoleResponse
            {
                IsSuccess = true,
                Message = _sharedLocalizer["RetrievedSuccessfully"],
                IsEnrolled = isEnrolled,
                CurrentUserRole = currentUserRole,
                SuperVisorId = supervisor?.UserId.ToString(),
                HeadOfOfficeId = headOfOfficeId == Guid.Empty ? null : headOfOfficeId.ToString()
            };

            return Result<GetUserRoleResponse>.Success(
                response,
                _sharedLocalizer["RetrievedSuccessfully"]
            );

        }
    }
}
