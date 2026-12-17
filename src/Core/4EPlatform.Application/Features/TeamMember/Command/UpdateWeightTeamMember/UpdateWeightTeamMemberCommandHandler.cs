using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.TeamMember.Command.UpdateWeightTeamMember
{
    /// <summary>
    /// Handler for processing UpdateWeightTeamMemberCommand requests.
    /// Validates user authorization, ensures total weight does not exceed 100%,
    /// and updates the weight distribution for team members in a case.
    /// </summary>
    /// <summary>
    /// Handler for processing <see cref="UpdateWeightTeamMemberCommand"/> to adjust team member weight distribution.
    /// </summary>
    public class UpdateWeightTeamMemberCommandHandler : IRequestHandler<UpdateWeightTeamMemberCommand, Result<UpdateWeightTeamMemberResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loginUserId;
        private readonly ILoginUserValidation loginUserValidation;
        
        /// <summary>
        /// Initializes a new instance of the UpdateWeightTeamMemberCommandHandler class.
        /// </summary>
        /// <param name="context">The unit of work for database operations</param>
        /// <param name="httpContextAccessor">The HTTP context accessor for user information</param>
        /// <param name="loginUserValidation">The login user validation service</param>
        public UpdateWeightTeamMemberCommandHandler(IUnitOfWork context,IHttpContextAccessor httpContextAccessor, ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = context;
            _loginUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            this.loginUserValidation = loginUserValidation;
        }

        public async Task<Result<UpdateWeightTeamMemberResponse>> Handle(UpdateWeightTeamMemberCommand request, CancellationToken cancellationToken)
        {
            var teamMembers = await _unitOfWork.Repository<CaseTeamMember>()
                    .GetAllAsTracking(tm => tm.CaseId == request.CaseId)
                    .ToListAsync(cancellationToken);

            var IsLoginUserInTeamMebmerAndMainAndActive = teamMembers
                 .Any(loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request.CaseId).Compile());
            if (!IsLoginUserInTeamMebmerAndMainAndActive) return Result.Error("YouAreNotAuthorizedToPerformThisAction");
            // enure that the total weight does not exceed 100
            var totalWeight = request.Request.TeamMembers.Sum(tm => tm.Weight);
            if (totalWeight == 100)
            {
                return Result.Error("Total weight of team members cannot exceed 100.");
            }
            foreach (var weightDto in request.Request.TeamMembers)
            {
                var teamMember = teamMembers.Where(tm => tm.TeamMemberType == weightDto.MemberType && tm.IsRepresntor == weightDto.IsRepresentor);

                foreach (var member in teamMember)
                {

                    member.MemberWeight = weightDto.Weight;
                }

            }
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Result.Success(new UpdateWeightTeamMemberResponse(), "UpdateSuccessfully");
        }

    }
}

