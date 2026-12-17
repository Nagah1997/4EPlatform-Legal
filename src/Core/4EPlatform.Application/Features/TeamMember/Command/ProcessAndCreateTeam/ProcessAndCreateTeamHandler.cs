using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberIndex;

namespace _4EPlatform.Application.Features.TeamMember.Command.ProcessAndCreateTeam
{
    /// <summary>
    /// Handles creating and updating case team members.
    /// 
    /// - Validates the case existence and the logged-in user's authorization.
    /// - Updates the case weight.
    /// - Determines the current stage type (Execution / Pleading).
    /// 
    /// - Handles team members based on case status:
    ///     • In Incoming Secretary scenario:
    ///         - Only Legal Represntor role is allowed.
    ///     
    ///     • In normal scenario:
    ///         - Processes main and representative members for each role
    ///           (Legal Study, Legal Certified, Legal Representative).
    ///         - Adds, updates, or soft-deletes members based on request data.
    /// 
    /// - Manages participants separately:
    ///     • Adds or updates participants.
    ///     • Removes participants not included in the request.
    /// 
    /// - Handles permissions:
    ///     • Adds, updates, or removes member permissions accordingly.
    /// 
    /// - Reorders team members after processing.
    /// - Sends notifications to affected users.
    /// 
    /// /// <returns>
    /// Result containing the processed case id after successfully creating or updating the team members
    /// </returns>
    /// </summary>

    /// <summary>
    /// Handler for processing <see cref="ProcessAndCreateTeamCommand"/> to form and configure a legal case team.
    /// </summary>
    public class ProcessAndCreateTeamHandler(
        IUnitOfWork _unitOfWork,
        ILoginUserValidation loginUserValidation,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        INotificationClient _notificationClient)
        : IRequestHandler<ProcessAndCreateTeamCommand, Result<ProcessAndCreateTeamResponse>>
    {
        public async Task<Result<ProcessAndCreateTeamResponse>> Handle(
            ProcessAndCreateTeamCommand request,
            CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            var cause = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == dto.CaseId)
                .Include(x => x.CaseTeamMembers)
                    .ThenInclude(x => x.CasePermissions)
                .FirstOrDefaultAsync(cancellationToken);

            if (cause == null)
                return Result.Error(_sharedLocalizer["NotFound"]);

            cause.CaseTeamMembers ??= new List<CaseTeamMember>();

            var existingMembers = cause.CaseTeamMembers
                .Where(x => x.State != State.Deleted)
                .ToList();

            var requestMembers = dto.TeamMembers ?? new List<CreateTeamMemberDto>();

            var isIncomingSecretary =
            (cause.CaseStatus == CaseStatus.Incoming ||
             cause.CaseStatus == CaseStatus.NewForExecution) &&
            existingMembers.Any(x =>
                x.TeamMemberType == TeamMemberType.LegalSecretary &&
                x.CaseMemberProgress == CaseMemberProgress.InProgress);

            var validator = new ProcessAndCreateTeamValidation(_sharedLocalizer, isIncomingSecretary);
            var validation = validator.Validate(dto);

            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var teamMembers = await _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsTracking(tm => tm.CaseId == dto.CaseId)
                .ToListAsync(cancellationToken);

            if (!teamMembers.Any(loginUserValidation
                    .IsLoginUserInTeamMebmerAndMainAndActive(dto.CaseId)
                    .Compile()))
            {
                return Result.Error("YouAreNotAuthorizedToPerformThisAction");
            }

            cause.Weight = dto.CaseWeight;

            var lastStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x =>
                    x.CaseId == dto.CaseId &&
                    x.CaseStageStatus == CaseStageStatus.Inprogress &&
                    x.LKPleadingStageId != null)
                .Include(x => x.LKPleadingStage)
                .OrderByDescending(x => x.CreatedOn)
                .FirstOrDefaultAsync(cancellationToken);

            bool? isExecution = lastStage?.LKPleadingStage?.IsExecution;

            if (isIncomingSecretary)
            {
                var allowedRoles = new[]
                {
                    TeamMemberType.LegalRepresntor
                };

                foreach (var role in allowedRoles)
                {
                    ProcessRoleWithRepresentative(
                        role,
                        requestMembers.ToList(),
                        existingMembers,
                        cause,
                        dto.CaseId,
                        isExecution);
                }
            }
            else
            {
                var rolesWithRepresentative = new[]
                {
                    TeamMemberType.LegalStudy,
                    TeamMemberType.LegalCertified,
                    TeamMemberType.LegalRepresntor
                };

                foreach (var role in rolesWithRepresentative)
                {
                    ProcessRoleWithRepresentative(
                        role,
                        requestMembers.ToList(),
                        existingMembers,
                        cause,
                        dto.CaseId,
                        isExecution);
                }

                // Participants
                var requestParticipants = requestMembers
                    .Where(x => x.TeamMemberType == TeamMemberType.Legalparticipant)
                    .ToList();

                foreach (var participant in requestParticipants)
                {
                    var existing = existingMembers.FirstOrDefault(x =>
                        x.TeamMemberType == TeamMemberType.Legalparticipant &&
                        x.UserId == participant.UserId);

                    if (existing != null)
                    {
                        existing.MemberWeight =
                            participant.MemberWeight ?? existing.MemberWeight;

                        existing.StageTeamMemberType = GetStageType(isExecution, true);

                        UpdatePermissions(existing, participant.MemberPermissions);
                    }
                    else
                    {
                        var newParticipant = new CaseTeamMember
                        {
                            UserId = participant.UserId,
                            TeamMemberType = TeamMemberType.Legalparticipant,
                            MemberWeight = participant.MemberWeight ?? 0,
                            IsRepresntor = false,
                            IsActive = true,
                            CaseId = dto.CaseId,
                            StageTeamMemberType = GetStageType(isExecution, false),
                            CasePermissions = new List<CasePermission>()
                        };

                        AddPermissions(newParticipant, participant.MemberPermissions, dto.CaseId);

                        cause.CaseTeamMembers.Add(newParticipant);
                    }
                }

                foreach (var existing in existingMembers
                    .Where(x => x.TeamMemberType == TeamMemberType.Legalparticipant))
                {
                    if (!requestParticipants.Any(x => x.UserId == existing.UserId))
                    {
                        RemovePermissions(existing);
                        existing.State = State.Deleted;
                    }
                }
            }

            var reorderError = ReOrderHelper.ReOrderTeamMembers(
                cause.CaseTeamMembers
                    .Where(x => x.State != State.Deleted)
                    .ToList());

            if (reorderError != null)
                return Result.Error(_sharedLocalizer[reorderError]);

            await _unitOfWork.Repository<Case>().UpdateAsync(cause);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var receivers = requestMembers.Select(x => x.UserId.ToString()).ToList();

            if (receivers.Any())
            {
                await _notificationClient.SendManyNotifications(
                    NotificationHelper.CreateCaseNotification(
                        CaseNotificationType.ProcessAndCreateTeam,
                        receivers,
                        cause.Id,
                        null));
            }

            return Result.Success(new ProcessAndCreateTeamResponse
            {
                CaseId = cause.Id
            }, _sharedLocalizer["UpdatedSuccessfully"]);
        }

        private void ProcessRoleWithRepresentative(
            TeamMemberType role,
            List<CreateTeamMemberDto> requestMembers,
            List<CaseTeamMember> existingMembers,
            Case cause,
            Guid caseId,
            bool? isExecution)
        {
            var requestMain = requestMembers
                .FirstOrDefault(x => x.TeamMemberType == role && !x.IsRepresntor);

            var requestRep = requestMembers
                .FirstOrDefault(x => x.TeamMemberType == role && x.IsRepresntor);

            var existingMain = existingMembers
                .FirstOrDefault(x => x.TeamMemberType == role && !x.IsRepresntor);

            var existingRep = existingMembers
                .FirstOrDefault(x => x.TeamMemberType == role && x.IsRepresntor);

            // MAIN
            if (requestMain != null)
            {
                if (existingMain != null && existingMain.UserId == requestMain.UserId)
                {
                    existingMain.MemberWeight =
                        requestMain.MemberWeight ?? existingMain.MemberWeight;

                    existingMain.StageTeamMemberType = GetStageType(isExecution, true);

                    UpdatePermissions(existingMain, requestMain.MemberPermissions);
                }
                else
                {
                    if (existingMain != null)
                    {
                        RemovePermissions(existingMain);
                        existingMain.State = State.Deleted;
                    }

                    var newMain = new CaseTeamMember
                    {
                        UserId = requestMain.UserId,
                        TeamMemberType = role,
                        MemberWeight = requestMain.MemberWeight ?? 0,
                        teamMemberChangeType = TeamMemberChangeType.Main,
                        IsRepresntor = false,
                        IsActive = true,
                        CaseId = caseId,
                        StageTeamMemberType = GetStageType(isExecution, false),
                        CasePermissions = new List<CasePermission>()
                    };

                    AddPermissions(newMain, requestMain.MemberPermissions, caseId);

                    cause.CaseTeamMembers.Add(newMain);
                    existingMain = newMain;
                }
            }
            else
            {
                if (existingMain != null)
                {
                    RemovePermissions(existingMain);
                    existingMain.State = State.Deleted;
                }
            }

            // REPRESENTATIVE
            if (requestRep != null && existingMain != null)
            {
                if (existingRep != null && existingRep.UserId == requestRep.UserId)
                {
                    existingRep.MemberWeight =
                        requestRep.MemberWeight ?? existingRep.MemberWeight;

                    existingRep.StageTeamMemberType = GetStageType(isExecution, true);

                    UpdatePermissions(existingRep, requestRep.MemberPermissions);
                }
                else
                {
                    if (existingRep != null)
                    {
                        RemovePermissions(existingRep);
                        existingRep.State = State.Deleted;
                    }

                    var newRep = new CaseTeamMember
                    {
                        UserId = requestRep.UserId,
                        TeamMemberType = role,
                        MemberWeight = requestRep.MemberWeight ?? 0,
                        teamMemberChangeType = TeamMemberChangeType.Main,
                        IsRepresntor = true,
                        IsActive = false,
                        CaseId = caseId,
                        Index = existingMain.Index,
                        StageTeamMemberType = GetStageType(isExecution, false),
                        CasePermissions = new List<CasePermission>()
                    };

                    AddPermissions(newRep, requestRep.MemberPermissions, caseId);

                    cause.CaseTeamMembers.Add(newRep);
                }
            }
            else
            {
                if (existingRep != null)
                {
                    RemovePermissions(existingRep);
                    existingRep.State = State.Deleted;
                }
            }
        }

        private StageTeamMemberType GetStageType(bool? isExec, bool personExists)
        {
            if (personExists)
                return isExec == true ? StageTeamMemberType.All : StageTeamMemberType.Pleading;

            return isExec == true ? StageTeamMemberType.Execution : StageTeamMemberType.Pleading;
        }

        private void AddPermissions(CaseTeamMember member, ICollection<CreateMemberCasePermissionDto>? permissions, Guid caseId)
        {
            if (permissions == null || !permissions.Any())
                return;

            member.CasePermissions ??= new List<CasePermission>();

            foreach (var permission in permissions)
            {
                member.CasePermissions.Add(new CasePermission
                {
                    ActionPermissionId = permission.ActionPermissionId,
                    CaseId = caseId
                });
            }
        }
        private void UpdatePermissions(CaseTeamMember member, ICollection<CreateMemberCasePermissionDto>? permissions)
        {
            member.CasePermissions ??= new List<CasePermission>();

            if (permissions == null || !permissions.Any())
            {
                RemovePermissions(member);
                return;
            }

            RemovePermissions(member);

            foreach (var permission in permissions)
            {
                member.CasePermissions.Add(new CasePermission
                {
                    ActionPermissionId = permission.ActionPermissionId,
                    CaseId = member.CaseId
                });
            }
        }
        private void RemovePermissions(CaseTeamMember member)
        {
            if (member.CasePermissions == null || !member.CasePermissions.Any())
                return;

            _unitOfWork.Repository<CasePermission>()
                .RemoveRange(member.CasePermissions);
        }
    }
}