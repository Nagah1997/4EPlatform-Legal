namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateLawsuitDetails
{
    public class UpdateCaseLawsuitDetailsHandler : IRequestHandler<UpdateCaseLawsuitDetailsCommand, Result<UpdateCaseLawsuitDetailsResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        private readonly IStringLocalizer<SharedResource> _ResourceLocalizer;

        public UpdateCaseLawsuitDetailsHandler(IUnitOfWork unitOfWork,
                                      IWebHostEnvironment hosting,
                                      IStringLocalizer<SharedResource> ResourceLocalizer,
                                      IHttpContextAccessor _httpContextAccessor
                                    )
        {
            _unitOfWork = unitOfWork;
            _ResourceLocalizer = ResourceLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        }

        /// <summary>
        /// Updates lawsuit details for a case (such as summary, description, attribution, and lawsuit requests)
        /// after verifying that the logged-in user has sufficient authorization on the case team.
        /// </summary>
        public async Task<Result<UpdateCaseLawsuitDetailsResponse>> Handle(
            UpdateCaseLawsuitDetailsCommand command,
            CancellationToken cancellationToken)
        {
               
            var caseEntity = await _unitOfWork.Repository<Case>()
                    .GetAllAsTracking(a => a.Id == command.request.CaseId)
                    .Include(c => c.LawsuitRequests)
                    .FirstOrDefaultAsync(cancellationToken);

            if (caseEntity == null)
                {
                    return Result<UpdateCaseLawsuitDetailsResponse>.Error(new ErrorList(new List<string> { _ResourceLocalizer["UserNotAuthorized"] }));

                }

            // Check if the current user is authorized to edit (must be Legal Study or higher)
            bool isAuthorized = await IsUserAuthorizedToEdit(caseEntity.Id, _loggedInUser);
               
            if (!isAuthorized)
                {
           
                    return Result<UpdateCaseLawsuitDetailsResponse>.Error(new ErrorList(new List<string> { _ResourceLocalizer["UserNotAuthorized"] }));
                }
                
            // Update basic fields           
            if (command.request.SummaryOfTheLawsuit != null)
                {
                    caseEntity.SummaryOfTheLawsuit = command.request.SummaryOfTheLawsuit;
                }
               
            if (command.request.LawsuitDescription != null)
                {
                    caseEntity.LawsuitDescription = command.request.LawsuitDescription;
                }
                
            if (command.request.Attribution != null)
                {
                    caseEntity.Attribution = command.request.Attribution;
                }

            // Update Lawsuit Requests
            if (command.request.LawsuitRequests != null)
            {
                await UpdateLawsuitRequests(caseEntity, command.request.LawsuitRequests, _loggedInUser);
            }
         
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Result<UpdateCaseLawsuitDetailsResponse>.Success(new UpdateCaseLawsuitDetailsResponse { }, _ResourceLocalizer["UpdatedSuccessfully"]);
        }

        private async Task<bool> IsUserAuthorizedToEdit(Guid caseId, Guid userId )
        {
            // Check if the user is a member of the case team with specific roles
            var caseTeamMember = await _unitOfWork.Repository<CaseTeamMember>().GetAllAsNoTracking(a => a.CaseId == caseId && a.UserId == userId)
                .FirstOrDefaultAsync();

            if (caseTeamMember == null)
                return false;

            // Allowed team member types for editing lawsuit details
            var allowedTypes = new[]
            {
                TeamMemberType.LegalStudy,        // 11 - الدارس
            };

            return Array.Exists(allowedTypes, t => t == caseTeamMember.TeamMemberType);
        }

        private async Task UpdateLawsuitRequests(
            Case caseEntity,
            List<LawsuitRequestDto> requestDtos,
            Guid userId)
        {
            // Get existing requests
            var existingRequests = caseEntity.LawsuitRequests.ToList();
            var addLawsuitRequest =new List<LawsuitRequest>();
            // Process each request DTO
            foreach (var dto in requestDtos)
            {
                if (dto.Id.HasValue)
                {
                    // Update existing request
                    var existingRequest = existingRequests.FirstOrDefault(r => r.Id == dto.Id.Value);
                    if (existingRequest != null)
                    {
                        if (dto.IsDeleted)
                        {
                            // Soft delete
                            existingRequest.State = State.Deleted;
                        }
                        else
                        {
                            // Update text
                            existingRequest.Description = dto.RequestText;
                        }
                    }
                }
                else if (!dto.IsDeleted && !string.IsNullOrWhiteSpace(dto.RequestText))
                {
                    // Add new request
                    var newRequest = new LawsuitRequest
                    {
                        CaseId = caseEntity.Id,
                        Description = dto.RequestText,
                    };

                   addLawsuitRequest.Add(newRequest);
                }
            }
            if (addLawsuitRequest != null)
            {
                await _unitOfWork.Repository<LawsuitRequest>().AddRangeAsync(addLawsuitRequest);
            }
          
        }
    }
}
