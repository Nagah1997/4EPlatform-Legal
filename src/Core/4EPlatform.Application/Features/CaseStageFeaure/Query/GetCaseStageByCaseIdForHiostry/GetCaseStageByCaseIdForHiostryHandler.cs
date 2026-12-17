using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos;
using _4EPlatform.Domain.Models.SessionModels;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseIdForHiostry
{
    public class GetCaseStageByCaseIdForHiostryHandler : IRequestHandler<GetCaseStageByCaseIdForHiostryQuery, Result<GetCaseStageByCaseIdForHiostryResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        public Guid _loggedInUserId;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly IUserClient _userClient;
        public GetCaseStageByCaseIdForHiostryHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IUserClient userClient,
            IHttpContextAccessor _httpContextAccessor,
            LookUpsService.LookUpsServiceClient lookUpsServiceProtom)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _userClient = userClient;
            _lookUpsServiceProto = lookUpsServiceProtom;
        }

        /// <summary>
        /// Retrieves the case stage history for a given case ID, providing stage transitions and timeline data.
        /// </summary>
        public async Task<Result<GetCaseStageByCaseIdForHiostryResponse>> Handle(GetCaseStageByCaseIdForHiostryQuery request, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Retrieves all case stages associated with a specific case.
            /// It returns detailed information about each stage including sessions,
            /// attachments, newspapers, and assigned team members.
            /// </summary>
            /// <param name="caseId">The unique identifier of the case.</param>
            /// <param name="isExecution">
            /// Optional flag used to filter execution stages only.
            /// If null, all case stages will be returned.
            /// </param>
            /// <returns>
            /// A result containing a list of case stages with related sessions,
            /// attachments, case newspapers, and team members.
            /// </returns>
            /// <exception cref="UnauthorizedAccessException">
            /// Thrown if the logged-in user does not have permission to access this case.
            /// </exception>
            /// 

            try
            {

                var caseStages = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                    .GetAllAsTracking(x => x.State != State.Deleted && x.CaseId == request.Request.CaseId &&
                                            (x.IsExecution == request.Request.IsExecution || request.Request.IsExecution == null)).ToListAsync(cancellationToken);

                if (caseStages == null || !caseStages.Any())
                {
                    return Result<GetCaseStageByCaseIdForHiostryResponse>.Error(_sharedLocalizer["NotFound"]);
                }

                StageTeamMemberType stageTeamMemberType = request.Request.IsExecution == true ? StageTeamMemberType.Execution : StageTeamMemberType.Pleading;

                var sessionReports = caseStages
                    .SelectMany(cs => cs.CaseStageSessions)
                    .Where(s => s.State != State.Deleted)
                    .SelectMany(s => s.SessionReport ?? Enumerable.Empty<SessionReport>())
                    .ToList();

                var attachmentTypeIds = sessionReports
                    .SelectMany(sr => sr.SessionReportAttachments)
                    .Where(a => a.State != State.Deleted)
                    .Select(a => a.LkAttachmentTypeId)
                    .Union(
                        caseStages.SelectMany(cs => cs.CaseStageSessions)
                            .Where(s => s.State != State.Deleted)
                            .SelectMany(s => s.CaseStageAttachments)
                            .Where(a => a.State != State.Deleted)
                            .Select(a => a.LkAttachmentTypeId))
                    .Union(
                        caseStages.SelectMany(cs => cs.CaseStageAttachments)
                            .Where(a => a.State != State.Deleted)
                            .Select(a => a.LkAttachmentTypeId))
                    .Union(
                        caseStages.SelectMany(cs => cs.CaseNewsPapers)
                            .Where(n => n.State != State.Deleted && n.CaseStageSessionId != null)
                            .SelectMany(n => n.CaseNewsPaperAttachments)
                            .Where(a => a.State != State.Deleted)
                            .Select(a => a.LkAttachmentTypeId))
                    .ToList().Distinct();

                var attachmentTypesRequest = new RequestedLookUpList();
                attachmentTypesRequest.LookUpId.AddRange(attachmentTypeIds.Select(id => id.ToString()).ToList());


                var attachmentTypes = await _lookUpsServiceProto.GetListLkAttachmentTypeAsync(
                    attachmentTypesRequest, cancellationToken: cancellationToken);

                var secretLevels = await _lookUpsServiceProto.GetAllSecretLevelAsync(
                    new RequestedLookUpAll { }, cancellationToken: cancellationToken);

                var caseData = caseStages.FirstOrDefault(x => x.State != State.Deleted)?.Case;
                var caseMembers = caseData?.CaseTeamMembers
                    .Where(x => x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main)
                    .ToList() ?? new List<_4EPlatform.Domain.Models.CaseModels.CaseTeamMember>();

                var caseMemberIds = caseMembers.Select(i => i.UserId).Distinct().ToList();

                var vacationDtos = await _userClient.GetNexVacationsByUserIds(caseMemberIds.Select(a => a.GetValueOrDefault()).ToList());
                var vacationDict = vacationDtos?
                  .Where(x => Guid.TryParse(x.UserId, out _))
                  .ToDictionary(x => Guid.Parse(x.UserId), x => x);

                var membersData = _userClient.GetUsersByIds(caseMemberIds.Select(x => x.ToString()).ToList()).Result;
                var currentTeamMemberType = caseStages?.FirstOrDefault(x => x.State != State.Deleted)?.Case?.CaseTeamMembers?.FirstOrDefault(x => x.UserId == _loggedInUserId)?.TeamMemberType;

                var dto = caseStages.Select(x => new GetCaseStageByCaseIdForHiostryDto
                {
                    Id = x.Id,
                    CurrentTeamMemberType = currentTeamMemberType,
                    PleadingStatus = x.Case.PleadingStatus,
                    CaseNumber = x.CaseNumber,
                    CaseStageStatus = x.CaseStageStatus,
                    JudgmentNumber = x.JudgmentNumber,
                    Index = x.Index,
                    IsExecution = x.IsExecution,
                    ParentCaseStageId = x.ParentCaseStageId,
                    CaseStageType = x.CaseStageType,
                    ExectionDocument = x.ExectionDocument,
                    CaseId = x.CaseId,
                    LKPleadingStageId = x.LKPleadingStageId,
                    LkCaseStatusId = x.LkCaseStatusId,
                    CourtAreaId = x.CourtAreaId,
                    IsClaimed = x.IsClaimed,
                    RegulatoryDurationId = x.RegulatoryDurationId,
                    JudgeName = x.JudgeName,
                    IsDeletion = x.IsDeletion,

                    CourtArea = x.CourtArea == null ? null : new CourtAreaDto
                    {
                        Id = x.CourtArea.Id,
                        NameAr = x.CourtArea.NameAr,
                        NameEn = x.CourtArea.NameEn,
                        LKCourtTypeId = x.CourtArea.LKCourtTypeId,
                        LKCourtTypeNameAr = x.CourtArea.lKCourtType == null ? null : x.CourtArea.lKCourtType.NameAr,
                        LKCourtTypeNameEn = x.CourtArea.lKCourtType == null ? null : x.CourtArea.lKCourtType.NameEn
                    },

                    PleadingStage = x.LKPleadingStage == null ? null : new PleadingCaseStageDto
                    {
                        Id = x.LKPleadingStage.Id,
                        NameAr = x.LKPleadingStage.NameAr,
                        NameEn = x.LKPleadingStage.NameEn,
                        pleadingType = x.LKPleadingStage.pleadingType,
                        IsExecution = x.LKPleadingStage.IsExecution,
                        pleadingData = x.LKPleadingStage.pleadingData,
                        LkCaseStatus = x.LKPleadingStage.LKCaseStatus == null ? null : new LkCaseStatusDto
                        {
                            NameAr = x.LKPleadingStage.LKCaseStatus.NameAr,
                            NameEn = x.LKPleadingStage.LKCaseStatus.NameEn,
                            IsHaveSession = x.LKPleadingStage.LKCaseStatus.IsHaveSession,
                            ExecutionStatus = x.LKPleadingStage.LKCaseStatus.ExecutionStatus,
                            LkCaseStatusType = x.LKPleadingStage.LKCaseStatus.LkCaseStatusType,
                            PleadingStatus = x.LKPleadingStage.LKCaseStatus.PleadingStatus
                        }
                    },

                    CaseStatus = x.LkCaseStatus == null ? null : new CaseStatusDto
                    {
                        Id = x.LkCaseStatus.Id,
                        NameAr = x.LkCaseStatus.NameAr,
                        NameEn = x.LkCaseStatus.NameEn,
                        IsHaveSession = x.LkCaseStatus.IsHaveSession
                    },
                    CaseStageExecution = x.CaseStageExecutions.FirstOrDefault(x => x.State != State.Deleted) == null ? null : new CaseStageExecutionDto
                    {
                        IsExecution = x.CaseStageExecutions?.FirstOrDefault(x => x.State != State.Deleted)?.IsExecution,
                        CreatedOn = x.CaseStageExecutions?.FirstOrDefault(x => x.State != State.Deleted)?.CreatedOn
                    },


                    RegulatoryDuration = x.RegulatoryDuration == null ? null : new RegulatoryDurationDto
                    {
                        Id = x.RegulatoryDuration.Id,
                        NameAr = x.RegulatoryDuration.NameAr,
                        NameEn = x.RegulatoryDuration.NameEn,
                        NumberOfDays = x.RegulatoryDuration.NumberOfDays
                    },
                    CasePersons = x.Case.CasePersons?
                        .Where(p => p.State != State.Deleted)
                        .Select(p => new CasePersonDto
                        {
                            CasePersonType = p.CasePersonType,
                            IdentityNumber = p.Litigant.IdentityNumber,
                            Name = p.Litigant.Name,
                            LKIdentityTypeId = p.Litigant.LKIdentityTypeId,
                            PhoneNumber = p.Litigant.PhoneNumber,
                            Template = p.Litigant.Template,
                        }).ToList() ?? new List<CasePersonDto>(),

                    CaseStageSessions = x.CaseStageSessions?
                    .Where(s => s.State != State.Deleted)
                    .Select(s => new CaseStageSessionDto
                    {
                        Id = s.Id,
                        SessionDate = s.SessionDate,
                        SessionTime = s.SessionTime,
                        DateExchangeMemo = s.DateExchangeMemo,
                        Reason = s.Reason,
                        sessionStatus = s.sessionStatus,
                        CaseStageId = s.CaseStageId,
                        SourceType = s.SourceType,
                        SessionReport = GetSessionReport(sessionReports, s.Id) == null ? null : new SessionReportDto
                        {
                            Id = GetSessionReport(sessionReports, s.Id).Id,
                            SessionResult = GetSessionReport(sessionReports, s.Id).SessionResult,
                            JudmentStatus = GetSessionReport(sessionReports, s.Id).JudmentStatus,
                            ReturnCaseDuration = GetSessionReport(sessionReports, s.Id).ReturnCaseDuration,
                            CaseResult = GetSessionReport(sessionReports, s.Id).CaseResult,
                            CaseStageSessionId = GetSessionReport(sessionReports, s.Id).CaseStageSessionId,
                            IsAttended = GetSessionReport(sessionReports, s.Id).IsAttended,
                            JudgmentComment = GetSessionReport(sessionReports, s.Id).JudgmentComment,
                            Notes = GetSessionReport(sessionReports, s.Id).Notes,
                            CreatedOn = GetSessionReport(sessionReports, s.Id).CreatedOn,
                            SummeryJudgmenType = GetSessionReport(sessionReports, s.Id).SummeryJudgmenType,
                            Reason = GetSessionReport(sessionReports, s.Id).Reason,
                            Attachments = GetSessionReport(sessionReports, s.Id).SessionReportAttachments?
                                .Where(a => a.State != State.Deleted)
                                .GroupBy(a => a.CreatedOn.Date)
                                .Select(g => new CaseStageSessionReportAttachmentGroupDto
                                {
                                    CreatedOn = g.Key,
                                    Attachments = g.Select(a =>
                                    {
                                        var attachmentType = attachmentTypes.LookUpData
                                            .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());
                                        var secretLevel = secretLevels.LookUpData
                                            .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());
                                        return new CaseStageSessionReportAttachmentDto
                                        {
                                            Id = a.Id,
                                            FileName = a.FileName,
                                            Name = a.Name,
                                            FileUrl = a.FileUrl,
                                            LkAttachmentTypeId = a.LkAttachmentTypeId,
                                            Description = a.Description,
                                            Note = a.Note,
                                            LkSecretLevelId = a.LkSecretLevelId,
                                            CreatedOn = a.CreatedOn,
                                            LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                            {
                                                NameAr = attachmentType.NameAr,
                                                NameEn = attachmentType.NameEn
                                            },
                                            LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                            {
                                                NameAr = secretLevel.NameAr,
                                                NameEn = secretLevel.NameEn
                                            }
                                        };
                                    }).ToList() ?? new List<CaseStageSessionReportAttachmentDto>()
                                }).ToList() ?? new List<CaseStageSessionReportAttachmentGroupDto>()
                        } ?? new SessionReportDto(),
                        CaseNewsPapers = s.CaseNewsPapers?
                        .Where(o => o.State != State.Deleted && o.CaseStageSessionId != null)
                        .Select(o => new CaseNewsPaperDto
                        {
                            Id = o.Id,
                            Name = o.Name,
                            TemplateId = o.TemplateId,
                            ExecutionProccessId = o.ExecutionProccessId,
                            Description = o.Description,
                            IsFinished = o.IsFinished,
                            CreatedOn = o.CreatedOn,
                            FilePath = o.FilePath,
                            Note = o.Note,
                            CaseNewsPaperType = o.CaseNewsPaperType,
                            CaseStatus = o.CaseStatus,
                            SourceType = o.SourceType,
                            ExecutionProccess = o.ExecutionProccess == null ? null : new ExecutionProccessDto
                            {
                                Id = o.ExecutionProccess.Id,
                                NameAr = o.ExecutionProccess.NameAr,
                                NameEn = o.ExecutionProccess.NameEn
                            },
                            CaseNewsPaperAttachments = o.CaseNewsPaperAttachments?
                                .Where(a => a.State != State.Deleted)
                                .GroupBy(a => a.CreatedOn.Date)
                                .Select(g => new CaseNewsPaperAttachmentGroupDto
                                {
                                    CreatedOn = g.Key,
                                    Attachments = g.Select(a =>
                                    {
                                        var attachmentType = attachmentTypes.LookUpData
                                            .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());

                                        var secretLevel = secretLevels.LookUpData
                                            .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());

                                        return new CaseNewsPaperAttachmentDto
                                        {
                                            Id = a.Id,
                                            FileName = a.FileName,
                                            Name = a.Name,
                                            CreatedOn = a.CreatedOn,
                                            FileUrl = a.FileUrl,
                                            LkAttachmentTypeId = a.LkAttachmentTypeId,
                                            Description = a.Description,

                                            Note = a.Note,
                                            LkSecretLevelId = a.LkSecretLevelId,
                                            LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                            {
                                                NameAr = attachmentType.NameAr,
                                                NameEn = attachmentType.NameEn
                                            },
                                            LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                            {
                                                NameAr = secretLevel.NameAr,
                                                NameEn = secretLevel.NameEn
                                            }
                                        };
                                    }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                            ReplyNewsPaperReplies = o.ReplyNewsPaperReplies?
                                .Where(r => r.State != State.Deleted)
                                .Select(r => r.ReplyCaseNewsPaper)
                                .Where(rp => rp.State != State.Deleted)
                                .Select(rp => new CaseNewsPaperDto
                                {
                                    Id = rp.Id,
                                    Name = rp.Name,
                                    TemplateId = rp.TemplateId,
                                    ExecutionProccessId = rp.ExecutionProccessId,
                                    Description = rp.Description,
                                    IsFinished = rp.IsFinished,
                                    CreatedOn = rp.CreatedOn,
                                    FilePath = rp.FilePath,
                                    Note = rp.Note,
                                    CaseNewsPaperType = rp.CaseNewsPaperType,
                                    CaseStatus = rp.CaseStatus,
                                    SourceType = rp.SourceType,
                                    ExecutionProccess = rp.ExecutionProccess == null ? null : new ExecutionProccessDto
                                    {
                                        Id = rp.ExecutionProccess.Id,
                                        NameAr = rp.ExecutionProccess.NameAr,
                                        NameEn = rp.ExecutionProccess.NameEn
                                    },
                                    CaseNewsPaperAttachments = rp.CaseNewsPaperAttachments?
                                        .Where(a => a.State != State.Deleted)
                                        .GroupBy(a => a.CreatedOn.Date)
                                        .Select(g => new CaseNewsPaperAttachmentGroupDto
                                        {
                                            CreatedOn = g.Key,
                                            Attachments = g.Select(a =>
                                            {
                                                var attachmentType = attachmentTypes.LookUpData
                                                    .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());
                                                var secretLevel = secretLevels.LookUpData
                                                    .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());
                                                return new CaseNewsPaperAttachmentDto
                                                {
                                                    Id = a.Id,
                                                    FileName = a.FileName,
                                                    Name = a.Name,
                                                    FileUrl = a.FileUrl,
                                                    LkAttachmentTypeId = a.LkAttachmentTypeId,
                                                    Description = a.Description,
                                                    Note = a.Note,
                                                    CreatedOn = a.CreatedOn,
                                                    LkSecretLevelId = a.LkSecretLevelId,
                                                    LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                                    {
                                                        NameAr = attachmentType.NameAr,
                                                        NameEn = attachmentType.NameEn
                                                    },
                                                    LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                                    {
                                                        NameAr = secretLevel.NameAr,
                                                    }
                                                };
                                            }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()



                                        }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                                }).ToList() ?? new List<CaseNewsPaperDto>(),

                            MainNewsPaperReplies = o.MainNewsPaperReplies?
                                .Where(r => r.State != State.Deleted)
                                .Select(r => r.ReplyCaseNewsPaper)
                                .Where(rp => rp.State != State.Deleted)
                                .Select(rp => new CaseNewsPaperDto
                                {
                                    Id = rp.Id,
                                    Name = rp.Name,
                                    TemplateId = rp.TemplateId,
                                    ExecutionProccessId = rp.ExecutionProccessId,
                                    Description = rp.Description,
                                    IsFinished = rp.IsFinished,
                                    CreatedOn = rp.CreatedOn,
                                    FilePath = rp.FilePath,
                                    Note = rp.Note,
                                    CaseNewsPaperType = rp.CaseNewsPaperType,
                                    CaseStatus = rp.CaseStatus,
                                    SourceType = rp.SourceType,
                                    ExecutionProccess = rp.ExecutionProccess == null ? null : new ExecutionProccessDto
                                    {
                                        Id = rp.ExecutionProccess.Id,
                                        NameAr = rp.ExecutionProccess.NameAr,
                                        NameEn = rp.ExecutionProccess.NameEn
                                    },
                                    CaseNewsPaperAttachments = rp.CaseNewsPaperAttachments?
                                        .Where(a => a.State != State.Deleted)
                                        .GroupBy(a => a.CreatedOn.Date)
                                        .Select(g => new CaseNewsPaperAttachmentGroupDto
                                        {
                                            CreatedOn = g.Key,
                                            Attachments = g.Select(a =>
                                            {
                                                var attachmentType = attachmentTypes.LookUpData
                                                    .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());
                                                var secretLevel = secretLevels.LookUpData
                                                    .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());
                                                return new CaseNewsPaperAttachmentDto
                                                {
                                                    Id = a.Id,
                                                    FileName = a.FileName,
                                                    Name = a.Name,
                                                    FileUrl = a.FileUrl,
                                                    LkAttachmentTypeId = a.LkAttachmentTypeId,
                                                    Description = a.Description,
                                                    Note = a.Note,
                                                    CreatedOn = a.CreatedOn,
                                                    LkSecretLevelId = a.LkSecretLevelId,
                                                    LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                                    {
                                                        NameAr = attachmentType.NameAr,
                                                        NameEn = attachmentType.NameEn
                                                    },
                                                    LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                                    {
                                                        NameAr = secretLevel.NameAr,
                                                    }
                                                };
                                            }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                        }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                                    CaseNewsPaperDepartments = rp.CaseNewsPaperDepartments?.Where(d => d.State != State.Deleted)
                                        .Select(d => new CaseNewsPaperDepartmentDTO
                                        {
                                            CaseNewsPaperDepartmentID = d.Id,
                                            DepartmentIdentity = d.DepartmentIdentity,
                                            CaseNewsPaperFieldDTO = d.CaseNewsPaperFields?
                                                .Where(f => f.State != State.Deleted)
                                                .Select(f => new CaseNewsPaperFieldDTO
                                                {
                                                    CaseNewsPaperFieldID = f.Id,
                                                    FiledIdentity = f.FiledIdentity,
                                                    CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins?
                                                    .Where(o => o.State != State.Deleted)
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    })
                                                    .ToList() ?? new List<CaseNewsPaperFieldOptinDto>()
                                                })
                                                .ToList() ?? new List<CaseNewsPaperFieldDTO>()
                                        })
                                        .ToList() ?? new List<CaseNewsPaperDepartmentDTO>(),
                                }).ToList() ?? new List<CaseNewsPaperDto>(),
                            CaseNewsPaperDepartments = o.CaseNewsPaperDepartments?.Where(d => d.State != State.Deleted)
                                .Select(d => new CaseNewsPaperDepartmentDTO
                                {
                                    DepartmentIdentity = d.DepartmentIdentity,
                                    CaseNewsPaperDepartmentID = d.Id,
                                    CaseNewsPaperFieldDTO = d.CaseNewsPaperFields?
                                        .Where(f => f.State != State.Deleted)
                                        .Select(f => new CaseNewsPaperFieldDTO
                                        {
                                            CaseNewsPaperFieldID = f.Id,
                                            FiledIdentity = f.FiledIdentity,
                                            CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins?
                                                    .Where(o => o.State != State.Deleted)
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    })
                                                    .ToList() ?? new List<CaseNewsPaperFieldOptinDto>()

                                        })
                                        .ToList() ?? new List<CaseNewsPaperFieldDTO>()
                                })
                                .ToList() ?? new List<CaseNewsPaperDepartmentDTO>(),

                        }).ToList() ?? new List<CaseNewsPaperDto>(),

                        CaseStageSessionAttachments = s.CaseStageAttachments?
                            .Where(a => a.State != State.Deleted)
                            .GroupBy(a => a.CreatedOn.Date)
                            .Select(g => new CaseStageSessionAttachmentGroupDto
                            {
                                CreatedOn = g.Key,
                                Attachments = g.Select(a =>
                                {
                                    var attachmentType = attachmentTypes.LookUpData
                                        .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());

                                    var secretLevel = secretLevels.LookUpData
                                        .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());

                                    return new CaseStageSessionAttachmentDto
                                    {
                                        Id = a.Id,
                                        FileName = a.FileName,
                                        Name = a.Name,
                                        FileUrl = a.FileUrl,
                                        LkAttachmentTypeId = a.LkAttachmentTypeId,
                                        Description = a.Description,
                                        Note = a.Note,
                                        LkSecretLevelId = a.LkSecretLevelId,
                                        SourceType = a.SourceType,
                                        IsJudgementFile = a.IsJudgementFile,
                                        CreatedOn = a.CreatedOn,
                                        LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                        {
                                            NameAr = attachmentType.NameAr,
                                            NameEn = attachmentType.NameEn
                                        },
                                        LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                        {
                                            NameAr = secretLevel.NameAr,
                                            NameEn = secretLevel.NameEn
                                        }
                                    };
                                }).ToList() ?? new List<CaseStageSessionAttachmentDto>()
                            }).ToList() ?? new List<CaseStageSessionAttachmentGroupDto>(),
                    }).ToList() ?? new List<CaseStageSessionDto>(),

                    CaseStageAttachments = x.CaseStageAttachments?
                            .Where(a => a.State != State.Deleted)
                            .GroupBy(a => a.CreatedOn.Date)
                            .Select(g => new CaseStageAttachmentGroupDto
                            {
                                CreatedOn = g.Key,
                                Attachments = g.Select(a =>
                                {
                                    var attachmentType = attachmentTypes.LookUpData
                                        .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());

                                    var secretLevel = secretLevels.LookUpData
                                        .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());

                                    return new CaseStageAttachmentDto
                                    {
                                        Id = a.Id,
                                        FileName = a.FileName,
                                        Name = a.Name,
                                        FileUrl = a.FileUrl,
                                        LkAttachmentTypeId = a.LkAttachmentTypeId,
                                        Description = a.Description,
                                        Note = a.Note,
                                        SourceType = a.SourceType,
                                        IsJudgementFile = a.IsJudgementFile,
                                        CreatedOn = a.CreatedOn,
                                        LkSecretLevelId = a.LkSecretLevelId,
                                        LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                        {
                                            NameAr = attachmentType.NameAr,
                                            NameEn = attachmentType.NameEn
                                        },
                                        LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                        {
                                            NameAr = secretLevel.NameAr,
                                            NameEn = secretLevel.NameEn
                                        }
                                    };
                                }).ToList() ?? new List<CaseStageAttachmentDto>()
                            }).ToList() ?? new List<CaseStageAttachmentGroupDto>(),
                    CaseNewsPapers = x.CaseNewsPapers?
                        .Where(n => n.State != State.Deleted && n.CaseStageSessionId == null)
                        .Select(n => new CaseNewsPaperDto
                        {
                            Id = n.Id,
                            Name = n.Name,
                            TemplateId = n.TemplateId,
                            ExecutionProccessId = n.ExecutionProccessId,
                            Description = n.Description,
                            IsFinished = n.IsFinished,
                            CreatedOn = n.CreatedOn,
                            FilePath = n.FilePath,
                            Note = n.Note,
                            CaseNewsPaperType = n.CaseNewsPaperType,
                            CaseStatus = n.CaseStatus,
                            SourceType = n.SourceType,
                            ExecutionProccess = n.ExecutionProccess == null ? null : new ExecutionProccessDto
                            {
                                Id = n.ExecutionProccess.Id,
                                NameAr = n.ExecutionProccess.NameAr,
                                NameEn = n.ExecutionProccess.NameEn
                            },
                            CaseNewsPaperAttachments = n.CaseNewsPaperAttachments?
                                .Where(a => a.State != State.Deleted)
                                .GroupBy(a => a.CreatedOn.Date)
                                .Select(g => new CaseNewsPaperAttachmentGroupDto
                                {
                                    CreatedOn = g.Key,
                                    Attachments = g.Select(a =>
                                    {
                                        var attachmentType = attachmentTypes.LookUpData
                                            .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());

                                        var secretLevel = secretLevels.LookUpData
                                            .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());

                                        return new CaseNewsPaperAttachmentDto
                                        {
                                            Id = a.Id,
                                            FileName = a.FileName,
                                            Name = a.Name,
                                            FileUrl = a.FileUrl,
                                            LkAttachmentTypeId = a.LkAttachmentTypeId,
                                            CreatedOn = a.CreatedOn,
                                            Description = a.Description,
                                            Note = a.Note,
                                            LkSecretLevelId = a.LkSecretLevelId,
                                            LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                            {
                                                NameAr = attachmentType.NameAr,
                                                NameEn = attachmentType.NameEn
                                            },
                                            LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                            {
                                                NameAr = secretLevel.NameAr,
                                                NameEn = secretLevel.NameEn
                                            }
                                        };
                                    }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),

                            ReplyNewsPaperReplies = n.ReplyNewsPaperReplies?
                                .Where(r => r.State != State.Deleted)
                                .Select(r => r.ReplyCaseNewsPaper)
                                .Where(rp => rp.State != State.Deleted)
                                .Select(rp => new CaseNewsPaperDto
                                {
                                    Id = rp.Id,
                                    Name = rp.Name,
                                    TemplateId = rp.TemplateId,
                                    ExecutionProccessId = rp.ExecutionProccessId,
                                    Description = rp.Description,
                                    IsFinished = rp.IsFinished,
                                    CreatedOn = rp.CreatedOn,
                                    FilePath = rp.FilePath,
                                    Note = rp.Note,
                                    CaseNewsPaperType = rp.CaseNewsPaperType,
                                    CaseStatus = rp.CaseStatus,
                                    SourceType = rp.SourceType,
                                    ExecutionProccess = rp.ExecutionProccess == null ? null : new ExecutionProccessDto
                                    {
                                        Id = rp.ExecutionProccess.Id,
                                        NameAr = rp.ExecutionProccess.NameAr,
                                        NameEn = rp.ExecutionProccess.NameEn
                                    },
                                    CaseNewsPaperAttachments = rp.CaseNewsPaperAttachments?
                                        .Where(a => a.State != State.Deleted)
                                        .GroupBy(a => a.CreatedOn.Date)
                                        .Select(g => new CaseNewsPaperAttachmentGroupDto
                                        {
                                            CreatedOn = g.Key,
                                            Attachments = g.Select(a =>
                                            {
                                                var attachmentType = attachmentTypes.LookUpData
                                                    .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());
                                                var secretLevel = secretLevels.LookUpData
                                                    .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());
                                                return new CaseNewsPaperAttachmentDto
                                                {
                                                    Id = a.Id,
                                                    FileName = a.FileName,
                                                    Name = a.Name,
                                                    FileUrl = a.FileUrl,
                                                    LkAttachmentTypeId = a.LkAttachmentTypeId,
                                                    Description = a.Description,
                                                    Note = a.Note,
                                                    CreatedOn = a.CreatedOn,
                                                    LkSecretLevelId = a.LkSecretLevelId,
                                                    LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                                    {
                                                        NameAr = attachmentType.NameAr,
                                                        NameEn = attachmentType.NameEn
                                                    },
                                                    LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                                    {
                                                        NameAr = secretLevel.NameAr,
                                                    }
                                                };
                                            }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()



                                        }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                                }).ToList() ?? new List<CaseNewsPaperDto>(),

                            MainNewsPaperReplies = n.MainNewsPaperReplies?
                                .Where(r => r.State != State.Deleted)
                                .Select(r => r.ReplyCaseNewsPaper)
                                .Where(rp => rp.State != State.Deleted)
                                .Select(rp => new CaseNewsPaperDto
                                {
                                    Id = rp.Id,
                                    Name = rp.Name,
                                    TemplateId = rp.TemplateId,
                                    ExecutionProccessId = rp.ExecutionProccessId,
                                    Description = rp.Description,
                                    IsFinished = rp.IsFinished,
                                    CreatedOn = rp.CreatedOn,
                                    FilePath = rp.FilePath,
                                    Note = rp.Note,
                                    CaseNewsPaperType = rp.CaseNewsPaperType,
                                    CaseStatus = rp.CaseStatus,
                                    SourceType = rp.SourceType,
                                    ExecutionProccess = rp.ExecutionProccess == null ? null : new ExecutionProccessDto
                                    {
                                        Id = rp.ExecutionProccess.Id,
                                        NameAr = rp.ExecutionProccess.NameAr,
                                        NameEn = rp.ExecutionProccess.NameEn
                                    },
                                    CaseNewsPaperAttachments = rp.CaseNewsPaperAttachments?
                                        .Where(a => a.State != State.Deleted)
                                        .GroupBy(a => a.CreatedOn.Date)
                                        .Select(g => new CaseNewsPaperAttachmentGroupDto
                                        {
                                            CreatedOn = g.Key,
                                            Attachments = g.Select(a =>
                                            {
                                                var attachmentType = attachmentTypes.LookUpData
                                                    .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());
                                                var secretLevel = secretLevels.LookUpData
                                                    .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());
                                                return new CaseNewsPaperAttachmentDto
                                                {
                                                    Id = a.Id,
                                                    FileName = a.FileName,
                                                    Name = a.Name,
                                                    FileUrl = a.FileUrl,
                                                    LkAttachmentTypeId = a.LkAttachmentTypeId,
                                                    Description = a.Description,
                                                    Note = a.Note,
                                                    CreatedOn = a.CreatedOn,
                                                    LkSecretLevelId = a.LkSecretLevelId,
                                                    LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                                    {
                                                        NameAr = attachmentType.NameAr,
                                                        NameEn = attachmentType.NameEn
                                                    },
                                                    LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                                    {
                                                        NameAr = secretLevel.NameAr,
                                                    }
                                                };
                                            }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                        }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                                    CaseNewsPaperDepartments = rp.CaseNewsPaperDepartments?.Where(d => d.State != State.Deleted)
                                        .Select(d => new CaseNewsPaperDepartmentDTO
                                        {
                                            DepartmentIdentity = d.DepartmentIdentity,
                                            CaseNewsPaperDepartmentID = d.Id,
                                            CaseNewsPaperFieldDTO = d.CaseNewsPaperFields?
                                                .Where(f => f.State != State.Deleted)
                                                .Select(f => new CaseNewsPaperFieldDTO
                                                {
                                                    CaseNewsPaperFieldID = f.Id,
                                                    FiledIdentity = f.FiledIdentity,
                                                    CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins?
                                                    .Where(o => o.State != State.Deleted)
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    })
                                                    .ToList() ?? new List<CaseNewsPaperFieldOptinDto>()

                                                })
                                                .ToList() ?? new List<CaseNewsPaperFieldDTO>()
                                        })
                                        .ToList() ?? new List<CaseNewsPaperDepartmentDTO>(),
                                }).ToList() ?? new List<CaseNewsPaperDto>(),

                            OwnerTeamMemberType = n.CaseTeamMember?.TeamMemberType,
                            IsApproved = n.IsApproved,
                            CaseNewsPaperDepartments = n.CaseNewsPaperDepartments?
                                .Where(d => d.State != State.Deleted)
                                .Select(d => new CaseNewsPaperDepartmentDTO
                                {
                                    DepartmentIdentity = d.DepartmentIdentity,
                                    CaseNewsPaperDepartmentID = d.Id,
                                    CaseNewsPaperFieldDTO = d.CaseNewsPaperFields?
                                        .Where(f => f.State != State.Deleted)
                                        .Select(f => new CaseNewsPaperFieldDTO
                                        {
                                            CaseNewsPaperFieldID = f.Id,
                                            FiledIdentity = f.FiledIdentity,
                                            CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins?
                                                    .Where(o => o.State != State.Deleted)
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    })
                                                    .ToList() ?? new List<CaseNewsPaperFieldOptinDto>()

                                        })
                                        .ToList() ?? new List<CaseNewsPaperFieldDTO>()
                                })
    .ToList() ?? new List<CaseNewsPaperDepartmentDTO>(),

                        }).ToList() ?? new List<CaseNewsPaperDto>(),


                    CourtReply = x.CaseNewsPapers?
                        .Where(n => n.CaseNewsPaperType == CaseNewsPaperType.ExecutionCourtRelpy)
                        .Select(n => new CaseNewsPaperDto
                        {
                            Id = n.Id,
                            Name = n.Name,
                            TemplateId = n.TemplateId,
                            ExecutionProccessId = n.ExecutionProccessId,
                            Description = n.Description,
                            IsFinished = n.IsFinished,
                            CreatedOn = n.CreatedOn,
                            FilePath = n.FilePath,
                            Note = n.Note,
                            CaseNewsPaperType = n.CaseNewsPaperType,
                            CaseStatus = n.CaseStatus,
                            SourceType = n.SourceType,
                            ExecutionProccess = n.ExecutionProccess == null ? null : new ExecutionProccessDto
                            {
                                Id = n.ExecutionProccess.Id,
                                NameAr = n.ExecutionProccess.NameAr,
                                NameEn = n.ExecutionProccess.NameEn
                            },
                            CaseNewsPaperAttachments = n.CaseNewsPaperAttachments?
                                .Where(a => a.State != State.Deleted)
                                .GroupBy(a => a.CreatedOn.Date)
                                .Select(g => new CaseNewsPaperAttachmentGroupDto
                                {
                                    CreatedOn = g.Key,
                                    Attachments = g.Select(a =>
                                    {
                                        var attachmentType = attachmentTypes.LookUpData
                                            .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());

                                        var secretLevel = secretLevels.LookUpData
                                            .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());

                                        return new CaseNewsPaperAttachmentDto
                                        {
                                            Id = a.Id,
                                            FileName = a.FileName,
                                            Name = a.Name,
                                            FileUrl = a.FileUrl,
                                            LkAttachmentTypeId = a.LkAttachmentTypeId,
                                            CreatedOn = a.CreatedOn,
                                            Description = a.Description,
                                            Note = a.Note,
                                            LkSecretLevelId = a.LkSecretLevelId,
                                            LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                            {
                                                NameAr = attachmentType.NameAr,
                                                NameEn = attachmentType.NameEn
                                            },
                                            LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                            {
                                                NameAr = secretLevel.NameAr,
                                                NameEn = secretLevel.NameEn
                                            }
                                        };
                                    }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                            CaseNewsPaperDepartments = n.CaseNewsPaperDepartments?
                                .Where(d => d.State != State.Deleted)
                                .Select(d => new CaseNewsPaperDepartmentDTO
                                {
                                    DepartmentIdentity = d.DepartmentIdentity,
                                    CaseNewsPaperDepartmentID = d.Id,
                                    CaseNewsPaperFieldDTO = d.CaseNewsPaperFields?
                                        .Where(f => f.State != State.Deleted)
                                        .Select(f => new CaseNewsPaperFieldDTO
                                        {
                                            CaseNewsPaperFieldID = f.Id,
                                            FiledIdentity = f.FiledIdentity,
                                            CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins?
                                                    .Where(o => o.State != State.Deleted)
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    })
                                                    .ToList() ?? new List<CaseNewsPaperFieldOptinDto>()

                                        })
                                        .ToList() ?? new List<CaseNewsPaperFieldDTO>()
                                })
                                .ToList() ?? new List<CaseNewsPaperDepartmentDTO>(),
                        }).ToList() ?? new List<CaseNewsPaperDto>(),

                    CaseTeamMembers = caseMembers.Where(x => x.State != State.Deleted && (x.StageTeamMemberType == stageTeamMemberType || x.StageTeamMemberType == StageTeamMemberType.All)).Select(m => new TeamMemberDto
                    {
                        Id = m.Id,
                        UserId = m.UserId,
                        UserName = GetUserFullName(m.UserId, membersData),
                        imgUrl = membersData.Where(x => x.UserId.ToLower() == m.UserId?.ToString()?.ToLower()).FirstOrDefault()?.ImgUrl,
                        ExternalUserName = m.ExternalUserName,
                        StageTeamMemberType = m.StageTeamMemberType,
                        MemberWeight = m.MemberWeight,
                        TeamMemberType = m.TeamMemberType,
                        CaseMemberProgress = m.CaseMemberProgress,
                        IsRepresntor = m.IsRepresntor,
                        CaseId = m.CaseId,
                        IsActive = m.IsActive,
                        teamMemberChangeType = m.teamMemberChangeType,
                        Index = m.Index,
                        vacationDtos = vacationDict!.TryGetValue(m.UserId!.Value, out var vacation) ? vacation : null

                    }).ToList() ?? new List<TeamMemberDto>(),
                    CaseStageHistory = x.CaseStageHistory?
                        .Where(h => h.State != State.Deleted)
                        .Select(h => new CaseStageHistoryDto
                        {
                            CreatedOn = h.CreatedOn,
                            HistoryAction = h.Action,
                        }).ToList() ?? new List<CaseStageHistoryDto>()
                }).ToList() ?? new List<GetCaseStageByCaseIdForHiostryDto>();

                return Result<GetCaseStageByCaseIdForHiostryResponse>.Success(new GetCaseStageByCaseIdForHiostryResponse
                {
                    Dto = dto
                });
            }
            catch (Exception ex)
            {
                return Result<GetCaseStageByCaseIdForHiostryResponse>.Error(_sharedLocalizer["ErrorOccurred"] + ": " + ex.Message);
            }
        }

        SessionReport GetSessionReport(List<SessionReport> sessionReports, Guid id)
        {
            if (sessionReports == null)
            {
                return null;
            }

            var sessionReport = sessionReports.Where(x => x.CaseStageSessionId == id).FirstOrDefault();

            return sessionReport;
        }

        string GetUserFullName(Guid? userId, List<ResponseGetUserById>? responseGetUserByIds)
        {
            if (userId == null)
            {
                return null;
            }

            var userData = responseGetUserByIds.Where(x => x.UserId.ToLower() == userId.ToString().ToLower()).FirstOrDefault();
            var userName = userData != null
                ? $"{userData.FirstName} {userData.SecondName} {userData.ThirdName} {userData.FourthName}"
                : null;

            return userName;
        }

    }
}
