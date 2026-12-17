using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByNewsPaperIds
{
    public class GetCaseStageByNewsPaperIdsHandler
        : IRequestHandler<GetCaseStageByNewsPaperIdsQuery, Result<GetCaseStageByNewsPaperIdsResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly IUserClient _userClient;
        private readonly IValidator<GetCaseStageByNewsPaperIdsRequest> _validator;
        public Guid _loggedInUserId;

        public GetCaseStageByNewsPaperIdsHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            LookUpsService.LookUpsServiceClient lookUpsServiceProto,
            IUserClient userClient,
            IHttpContextAccessor httpContextAccessor,
            IValidator<GetCaseStageByNewsPaperIdsRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _lookUpsServiceProto = lookUpsServiceProto;
            _userClient = userClient;
            _validator = validator;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
        }

        /// <summary>
        /// Retrieves case stages associated with the specified newspaper IDs.
        /// </summary>
        public async Task<Result<GetCaseStageByNewsPaperIdsResponse>> Handle(
            GetCaseStageByNewsPaperIdsQuery request,
            CancellationToken cancellationToken)
        {
            /// <summary>
            /// Retrieves all case stages associated with a specific case,
            /// but filters CaseNewsPapers (stage-level, session-level, and CourtReply)
            /// to only include newspapers whose IDs appear in the provided NewsPaperIds list.
            /// All other stage data (sessions, attachments, team members) is returned in full.
            /// </summary>

            try
            {
                var validationResult = await _validator.ValidateAsync(request.Request, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return Result<GetCaseStageByNewsPaperIdsResponse>.Error(
                        new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
                }

                var newspaperIds = request.Request.NewsPaperIds;

                var caseStages = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                    .GetAllAsNoTracking(x => x.State != State.Deleted && x.CaseId == request.Request.CaseId &&
                                           (x.LkCaseStatus.LkCaseStatusType != LkCaseStatusType.Requset ||
                                            (x.LkCaseStatus.LkCaseStatusType == LkCaseStatusType.Requset &&
                                            !x.Case.CaseStages.Select(o => o.ParentCaseStageId).Contains(x.Id))) &&
                                            (x.IsExecution == request.Request.IsExecution || request.Request.IsExecution == null))
                    .OrderBy(x => x.CreatedOn)
                    .Select(x => new GetCaseStageByCaseIdDto
                    {
                        Id = x.Id,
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
                            IsExecution = x.CaseStageExecutions.FirstOrDefault(x => x.State != State.Deleted).IsExecution,
                            CreatedOn = x.CaseStageExecutions.FirstOrDefault(x => x.State != State.Deleted).CreatedOn
                        },

                        RegulatoryDuration = x.RegulatoryDuration == null ? null : new RegulatoryDurationDto
                        {
                            Id = x.RegulatoryDuration.Id,
                            NameAr = x.RegulatoryDuration.NameAr,
                            NameEn = x.RegulatoryDuration.NameEn,
                            NumberOfDays = x.RegulatoryDuration.NumberOfDays
                        },

                        CasePersons = x.Case.CasePersons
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

                        CaseStageSessions = x.CaseStageSessions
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
                            SessionReport = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted) != null ? new SessionReportDto
                            {
                                Id = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).Id,
                                SessionResult = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).SessionResult,
                                JudmentStatus = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).JudmentStatus,
                                ReturnCaseDuration = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).ReturnCaseDuration,
                                CaseResult = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).CaseResult,
                                CaseStageSessionId = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).CaseStageSessionId,
                                IsAttended = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).IsAttended,
                                JudgmentComment = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).JudgmentComment,
                                Notes = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).Notes,
                                CreatedOn = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).CreatedOn,
                                SummeryJudgmenType = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).SummeryJudgmenType,
                                Reason = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).Reason,
                                Attachments = s.SessionReport.FirstOrDefault(a => a.State != State.Deleted).SessionReportAttachments
                                    .Where(a => a.State != State.Deleted)
                                    .GroupBy(a => a.CreatedOn.Date)
                                    .Select(g => new CaseStageSessionReportAttachmentGroupDto
                                    {
                                        CreatedOn = g.Key,
                                        Attachments = g.Select(a => new CaseStageSessionReportAttachmentDto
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
                                        }).ToList() ?? new List<CaseStageSessionReportAttachmentDto>()
                                    }).ToList() ?? new List<CaseStageSessionReportAttachmentGroupDto>()
                            } : null,

                            // ── FILTER: only newspapers in the provided list ──────────────
                            CaseNewsPapers = s.CaseNewsPapers
                            .Where(o => o.State != State.Deleted
                                     && o.CaseStageSessionId != null
                                     && newspaperIds.Contains(o.Id))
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
                                CaseNewsPaperDepartments = o.CaseNewsPaperDepartments
                                .Where(d => d.State != State.Deleted)
                                .Select(d => new CaseNewsPaperDepartmentDTO
                                {
                                    DepartmentIdentity = d.DepartmentIdentity,
                                    CaseNewsPaperDepartmentID = d.Id,
                                    CaseNewsPaperFieldDTO = d.CaseNewsPaperFields
                                        .Where(f => f.State != State.Deleted)
                                        .Select(f => new CaseNewsPaperFieldDTO
                                        {
                                            CaseNewsPaperFieldID = f.Id,
                                            FiledIdentity = f.FiledIdentity,
                                            CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    }).ToList()

                                        })
                                        .ToList()
                                })
                                .ToList(),
                                CaseNewsPaperAttachments = o.CaseNewsPaperAttachments
                                    .Where(a => a.State != State.Deleted)
                                    .GroupBy(a => a.CreatedOn.Date)
                                    .Select(g => new CaseNewsPaperAttachmentGroupDto
                                    {
                                        CreatedOn = g.Key,
                                        Attachments = g.Select(a => new CaseNewsPaperAttachmentDto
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
                                        }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                    }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                                ReplyNewsPaperReplies = o.ReplyNewsPaperReplies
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
                                        CaseNewsPaperDepartments = rp.CaseNewsPaperDepartments
                                            .Where(d => d.State != State.Deleted)
                                            .Select(d => new CaseNewsPaperDepartmentDTO
                                            {
                                                CaseNewsPaperDepartmentID = d.Id,
                                                DepartmentIdentity = d.DepartmentIdentity,
                                                CaseNewsPaperFieldDTO = d.CaseNewsPaperFields
                                                    .Where(f => f.State != State.Deleted)
                                                    .Select(f => new CaseNewsPaperFieldDTO
                                                    {
                                                        CaseNewsPaperFieldID = f.Id,
                                                        FiledIdentity = f.FiledIdentity,
                                                        CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins
                                                    .Where(o => o.State != State.Deleted)
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    })
                                                    .ToList()

                                                    })
                                                    .ToList()
                                            })
                                            .ToList(),
                                        CaseNewsPaperAttachments = rp.CaseNewsPaperAttachments
                                            .Where(a => a.State != State.Deleted)
                                            .GroupBy(a => a.CreatedOn.Date)
                                            .Select(g => new CaseNewsPaperAttachmentGroupDto
                                            {
                                                CreatedOn = g.Key,
                                                Attachments = g.Select(a => new CaseNewsPaperAttachmentDto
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
                                                }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                            }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                                    }).ToList() ?? new List<CaseNewsPaperDto>(),

                                MainNewsPaperReplies = o.MainNewsPaperReplies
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
                                        CaseNewsPaperDepartments = rp.CaseNewsPaperDepartments
                                            .Where(d => d.State != State.Deleted)
                                            .Select(d => new CaseNewsPaperDepartmentDTO
                                            {
                                                DepartmentIdentity = d.DepartmentIdentity,
                                                CaseNewsPaperDepartmentID = d.Id,
                                                CaseNewsPaperFieldDTO = d.CaseNewsPaperFields
                                                    .Where(f => f.State != State.Deleted)
                                                    .Select(f => new CaseNewsPaperFieldDTO
                                                    {
                                                        CaseNewsPaperFieldID = f.Id,
                                                        FiledIdentity = f.FiledIdentity,
                                                        CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    })
                                                    .ToList()

                                                    })
                                                    .ToList()
                                            })
                                            .ToList(),
                                        CaseNewsPaperAttachments = rp.CaseNewsPaperAttachments
                                            .Where(a => a.State != State.Deleted)
                                            .GroupBy(a => a.CreatedOn.Date)
                                            .Select(g => new CaseNewsPaperAttachmentGroupDto
                                            {
                                                CreatedOn = g.Key,
                                                Attachments = g.Select(a => new CaseNewsPaperAttachmentDto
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
                                                }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                            }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                                    }).ToList() ?? new List<CaseNewsPaperDto>(),

                            }).ToList() ?? new List<CaseNewsPaperDto>(),

                            CaseStageSessionAttachments = s.CaseStageAttachments
                                .Where(a => a.State != State.Deleted)
                                .GroupBy(a => a.CreatedOn.Date)
                                .Select(g => new CaseStageSessionAttachmentGroupDto
                                {
                                    CreatedOn = g.Key,
                                    Attachments = g.Select(a => new CaseStageSessionAttachmentDto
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
                                    }).ToList() ?? new List<CaseStageSessionAttachmentDto>()
                                }).ToList() ?? new List<CaseStageSessionAttachmentGroupDto>(),
                        }).ToList() ?? new List<CaseStageSessionDto>(),

                        CaseStageAttachments = x.CaseStageAttachments
                            .Where(a => a.State != State.Deleted)
                            .GroupBy(a => a.CreatedOn.Date)
                            .Select(g => new CaseStageAttachmentGroupDto
                            {
                                CreatedOn = g.Key,
                                Attachments = g.Select(a => new CaseStageAttachmentDto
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
                                }).ToList() ?? new List<CaseStageAttachmentDto>()
                            }).ToList() ?? new List<CaseStageAttachmentGroupDto>(),

                        // ── FILTER: only newspapers in the provided list ──────────────
                        CaseNewsPapers = x.CaseNewsPapers.Where(n => n.State != State.Deleted
                                     && n.CaseStageSessionId == null
                                     && newspaperIds.Contains(n.Id))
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
                                TemplateContetn = n.Description,
                                ExecutionProccess = n.ExecutionProccess == null ? null : new ExecutionProccessDto
                                {
                                    Id = n.ExecutionProccess.Id,
                                    NameAr = n.ExecutionProccess.NameAr,
                                    NameEn = n.ExecutionProccess.NameEn
                                },
                                CaseNewsPaperDepartments = n.CaseNewsPaperDepartments
                                    .Where(d => d.State != State.Deleted)
                                    .Select(d => new CaseNewsPaperDepartmentDTO
                                    {
                                        DepartmentIdentity = d.DepartmentIdentity,
                                        CaseNewsPaperDepartmentID = d.Id,
                                        CaseNewsPaperFieldDTO = d.CaseNewsPaperFields
                                            .Where(f => f.State != State.Deleted)
                                            .Select(f => new CaseNewsPaperFieldDTO
                                            {
                                                CaseNewsPaperFieldID = f.Id,
                                                FiledIdentity = f.FiledIdentity,
                                                CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins
                                                    .Where(o => o.State != State.Deleted)
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    })
                                                    .ToList()

                                            })
                                            .ToList()
                                    })
                                    .ToList(),
                                CaseNewsPaperAttachments = n.CaseNewsPaperAttachments
                                    .Where(a => a.State != State.Deleted)
                                    .GroupBy(a => a.CreatedOn.Date)
                                    .Select(g => new CaseNewsPaperAttachmentGroupDto
                                    {
                                        CreatedOn = g.Key,
                                        Attachments = g.Select(a => new CaseNewsPaperAttachmentDto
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
                                        }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                    }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),

                                ReplyNewsPaperReplies = n.ReplyNewsPaperReplies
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
                                        CaseNewsPaperDepartments = rp.CaseNewsPaperDepartments
                                            .Where(d => d.State != State.Deleted)
                                            .Select(d => new CaseNewsPaperDepartmentDTO
                                            {
                                                DepartmentIdentity = d.DepartmentIdentity,
                                                CaseNewsPaperDepartmentID = d.Id,
                                                CaseNewsPaperFieldDTO = d.CaseNewsPaperFields
                                                    .Where(f => f.State != State.Deleted)
                                                    .Select(f => new CaseNewsPaperFieldDTO
                                                    {
                                                        CaseNewsPaperFieldID = f.Id,
                                                        FiledIdentity = f.FiledIdentity,
                                                        CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    })
                                                    .ToList()

                                                    })
                                                    .ToList()
                                            })
                                            .ToList(),
                                        CaseNewsPaperAttachments = rp.CaseNewsPaperAttachments
                                            .Where(a => a.State != State.Deleted)
                                            .GroupBy(a => a.CreatedOn.Date)
                                            .Select(g => new CaseNewsPaperAttachmentGroupDto
                                            {
                                                CreatedOn = g.Key,
                                                Attachments = g.Select(a => new CaseNewsPaperAttachmentDto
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
                                                }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                            }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                                    }).ToList() ?? new List<CaseNewsPaperDto>(),

                                MainNewsPaperReplies = n.MainNewsPaperReplies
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
                                        CaseNewsPaperDepartments = rp.CaseNewsPaperDepartments
                                            .Where(d => d.State != State.Deleted)
                                            .Select(d => new CaseNewsPaperDepartmentDTO
                                            {
                                                DepartmentIdentity = d.DepartmentIdentity,
                                                CaseNewsPaperDepartmentID = d.Id,
                                                CaseNewsPaperFieldDTO = d.CaseNewsPaperFields
                                                    .Where(f => f.State != State.Deleted)
                                                    .Select(f => new CaseNewsPaperFieldDTO
                                                    {
                                                        CaseNewsPaperFieldID = f.Id,
                                                        FiledIdentity = f.FiledIdentity,
                                                        CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    })
                                                    .ToList()

                                                    })
                                                    .ToList()
                                            })
                                            .ToList(),
                                        CaseNewsPaperAttachments = rp.CaseNewsPaperAttachments
                                            .Where(a => a.State != State.Deleted)
                                            .GroupBy(a => a.CreatedOn.Date)
                                            .Select(g => new CaseNewsPaperAttachmentGroupDto
                                            {
                                                CreatedOn = g.Key,
                                                Attachments = g.Select(a => new CaseNewsPaperAttachmentDto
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
                                                }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                            }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                                    }).ToList() ?? new List<CaseNewsPaperDto>(),

                                OwnerTeamMemberType = n.CaseTeamMember != null ? n.CaseTeamMember.TeamMemberType : null,
                                IsApproved = n.IsApproved,

                            }).ToList() ?? new List<CaseNewsPaperDto>(),

                        // ── FILTER: court replies restricted to the provided list ──────
                        CourtReply = x.CaseNewsPapers.Where(n => n.CaseNewsPaperType == CaseNewsPaperType.ExecutionCourtRelpy && newspaperIds.Contains(n.Id))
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
                            TemplateContetn = n.Description,
                            ExecutionProccess = n.ExecutionProccess == null ? null : new ExecutionProccessDto
                            {
                                Id = n.ExecutionProccess.Id,
                                NameAr = n.ExecutionProccess.NameAr,
                                NameEn = n.ExecutionProccess.NameEn
                            },
                            CaseNewsPaperDepartments = n.CaseNewsPaperDepartments
                            .Where(d => d.State != State.Deleted)
                            .Select(d => new CaseNewsPaperDepartmentDTO
                            {
                                DepartmentIdentity = d.DepartmentIdentity,
                                CaseNewsPaperDepartmentID = d.Id,
                                CaseNewsPaperFieldDTO = d.CaseNewsPaperFields
                                    .Where(f => f.State != State.Deleted)
                                    .Select(f => new CaseNewsPaperFieldDTO
                                    {
                                        CaseNewsPaperFieldID = f.Id,
                                        FiledIdentity = f.FiledIdentity,
                                        CaseNewsPaperFieldOptinDtos = f.CaseNewsPaperFieldOptins
                                                    .Select(o => new CaseNewsPaperFieldOptinDto
                                                    {
                                                        CaseNewsPaperFieldOptinID = o.Id,
                                                        CaseNewsPaperFieldOptinIdentity = o.CaseNewsPaperFieldId
                                                    })
                                                    .ToList()

                                    })
                                    .ToList()
                            })
                            .ToList(),
                            CaseNewsPaperAttachments = n.CaseNewsPaperAttachments
                                .Where(a => a.State != State.Deleted)
                                .GroupBy(a => a.CreatedOn.Date)
                                .Select(g => new CaseNewsPaperAttachmentGroupDto
                                {
                                    CreatedOn = g.Key,
                                    Attachments = g.Select(a => new CaseNewsPaperAttachmentDto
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
                                    }).ToList() ?? new List<CaseNewsPaperAttachmentDto>()
                                }).ToList() ?? new List<CaseNewsPaperAttachmentGroupDto>(),
                        }).ToList() ?? new List<CaseNewsPaperDto>(),
                        CaseStageHistory = x.CaseStageHistory
                        .Where(h => h.State != State.Deleted)
                        .Select(h => new CaseStageHistoryDto
                        {
                            CreatedOn = h.CreatedOn,
                            HistoryAction = h.Action,
                        }).ToList() ?? new List<CaseStageHistoryDto>()
                    }).ToListAsync();

                if (caseStages == null || !caseStages.Any())
                {
                    return Result<GetCaseStageByNewsPaperIdsResponse>.Success(null);
                }

                var attachmentTypeIds = GetLkAttachmentTypeIds(caseStages);
                ResponseLookUpList? attachmentTypes = null;

                if (attachmentTypeIds != null && attachmentTypeIds.Any())
                {
                    var attachmentTypesRequest = new RequestedLookUpList();
                    attachmentTypesRequest.LookUpId.AddRange(attachmentTypeIds?.Select(id => id.ToString()).ToList());
                    attachmentTypes = await _lookUpsServiceProto.GetListLkAttachmentTypeAsync(
                        attachmentTypesRequest, cancellationToken: cancellationToken);
                }

                var secretLevels = await _lookUpsServiceProto.GetAllSecretLevelAsync(
                    new RequestedLookUpAll { }, cancellationToken: cancellationToken);

                var caseId = caseStages.FirstOrDefault()?.CaseId;

                var allTeamMembers = _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseTeamMember>()
                    .GetAllAsNoTracking(x => x.CaseId == caseId && x.State != State.Deleted)
                    .ToList() ?? new List<_4EPlatform.Domain.Models.CaseModels.CaseTeamMember>();

                var caseMembers = allTeamMembers
                    .Where(x => x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main)
                    .ToList() ?? new List<_4EPlatform.Domain.Models.CaseModels.CaseTeamMember>();

                var caseMemberIds = caseMembers.Select(i => i.UserId).Distinct().ToList();

                var membersData = await _userClient.GetUsersByIds(caseMemberIds?.Select(x => x.ToString())?.ToList());

                StageTeamMemberType stageTeamMemberType = request.Request.IsExecution == true
                    ? StageTeamMemberType.Execution
                    : StageTeamMemberType.Pleading;

                foreach (var item in caseStages)
                {
                    if (membersData != null && membersData.Any())
                    {
                        item.CaseTeamMembers = caseMembers
                          .Where(x => (x.StageTeamMemberType == stageTeamMemberType || x.StageTeamMemberType == StageTeamMemberType.All))
                          .Select(a => new TeamMemberDto
                          {
                              Id = a.Id,
                              UserId = a.UserId,
                              UserName = GetUserFullName(a.UserId, membersData),
                              imgUrl = membersData.Where(x => x.UserId.ToLower() == a.UserId?.ToString()?.ToLower()).FirstOrDefault()?.ImgUrl,
                              ExternalUserName = a.ExternalUserName,
                              StageTeamMemberType = a.StageTeamMemberType,
                              MemberWeight = a.MemberWeight,
                              TeamMemberType = a.TeamMemberType,
                              CaseMemberProgress = a.CaseMemberProgress,
                              IsRepresntor = a.IsRepresntor,
                              CaseId = a.CaseId,
                              IsActive = a.IsActive,
                              teamMemberChangeType = a.teamMemberChangeType,
                              Index = a.Index,
                          })
                          .ToList();
                    }

                    item.CurrentTeamMemberType = allTeamMembers.FirstOrDefault(x => x.UserId == _loggedInUserId)?.TeamMemberType;

                    foreach (var session in item.CaseStageSessions)
                    {
                        foreach (var attachment in session?.CaseStageSessionAttachments?.SelectMany(a => a.Attachments))
                        {
                            CaseStageSessionAttachment(attachment, attachmentTypes);
                            CaseStageSessionsecretLevel(attachment, secretLevels);
                        }

                        if (session?.SessionReport != null)
                        {
                            foreach (var attachment in session?.SessionReport?.Attachments?.SelectMany(a => a.Attachments))
                            {
                                var secretLevel = secretLevels?.LookUpData?
                               .FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkSecretLevelId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));

                                attachment.LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                {
                                    NameAr = secretLevel.NameAr,
                                    NameEn = secretLevel.NameEn
                                };

                                var attachmentType = attachmentTypes?.LookUpData?.FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkAttachmentTypeId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                                attachment.LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                {
                                    NameAr = attachmentType.NameAr,
                                    NameEn = attachmentType.NameEn
                                };
                            }
                        }

                        foreach (var caseNewsPaper in session?.CaseNewsPapers)
                        {
                            foreach (var attachment in caseNewsPaper.CaseNewsPaperAttachments?.SelectMany(a => a.Attachments))
                            {
                                var secretLevel = secretLevels?.LookUpData?
                                .FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkSecretLevelId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                                attachment.LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                {
                                    NameAr = secretLevel.NameAr,
                                    NameEn = secretLevel.NameEn
                                };
                                var attachmentType = attachmentTypes?.LookUpData?.FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkAttachmentTypeId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                                attachment.LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                {
                                    NameAr = attachmentType.NameAr,
                                    NameEn = attachmentType.NameEn
                                };
                            }
                            foreach (var attachment in caseNewsPaper?.ReplyNewsPaperReplies?.SelectMany(r => r.CaseNewsPaperAttachments).SelectMany(a => a.Attachments))
                            {
                                var secretLevel = secretLevels?.LookUpData?
                                .FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkSecretLevelId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                                attachment.LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                {
                                    NameAr = secretLevel.NameAr,
                                    NameEn = secretLevel.NameEn
                                };
                                var attachmentType = attachmentTypes?.LookUpData?.FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkAttachmentTypeId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                                attachment.LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                {
                                    NameAr = attachmentType.NameAr,
                                    NameEn = attachmentType.NameEn
                                };
                            }
                            foreach (var attachment in caseNewsPaper?.MainNewsPaperReplies?.SelectMany(r => r.CaseNewsPaperAttachments).SelectMany(a => a.Attachments))
                            {
                                var secretLevel = secretLevels?.LookUpData?
                                .FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkSecretLevelId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                                attachment.LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                                {
                                    NameAr = secretLevel.NameAr,
                                    NameEn = secretLevel.NameEn
                                };
                                var attachmentType = attachmentTypes?.LookUpData?.FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkAttachmentTypeId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                                attachment.LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                                {
                                    NameAr = attachmentType.NameAr,
                                    NameEn = attachmentType.NameEn
                                };
                            }
                        }
                    }

                    foreach (var attachment in item.CaseStageAttachments?.SelectMany(a => a.Attachments))
                    {
                        var secretLevel = secretLevels?.LookUpData?
                            .FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkSecretLevelId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                        attachment.LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                        {
                            NameAr = secretLevel.NameAr,
                            NameEn = secretLevel.NameEn
                        };
                        var attachmentType = attachmentTypes?.LookUpData?.FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkAttachmentTypeId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                        attachment.LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                        {
                            NameAr = attachmentType.NameAr,
                            NameEn = attachmentType.NameEn
                        };
                    }

                    foreach (var newsPaper in item.CaseNewsPapers)
                    {
                        foreach (var attachment in newsPaper.CaseNewsPaperAttachments?.SelectMany(a => a.Attachments))
                        {
                            var secretLevel = secretLevels?.LookUpData?
                            .FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkSecretLevelId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                            attachment.LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                            {
                                NameAr = secretLevel.NameAr,
                                NameEn = secretLevel.NameEn
                            };
                            var attachmentType = attachmentTypes.LookUpData?.FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkAttachmentTypeId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                            attachment.LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                            {
                                NameAr = attachmentType.NameAr,
                                NameEn = attachmentType.NameEn
                            };
                        }

                        foreach (var attachment in newsPaper.ReplyNewsPaperReplies?.SelectMany(r => r.CaseNewsPaperAttachments).SelectMany(a => a.Attachments))
                        {
                            var secretLevel = secretLevels?.LookUpData?
                            .FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkSecretLevelId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                            attachment.LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                            {
                                NameAr = secretLevel.NameAr,
                                NameEn = secretLevel.NameEn
                            };
                            var attachmentType = attachmentTypes?.LookUpData?.FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkAttachmentTypeId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                            attachment.LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                            {
                                NameAr = attachmentType.NameAr,
                                NameEn = attachmentType.NameEn
                            };
                        }

                        foreach (var attachment in newsPaper.MainNewsPaperReplies?.SelectMany(r => r.CaseNewsPaperAttachments).SelectMany(a => a.Attachments))
                        {
                            var secretLevel = secretLevels?.LookUpData?
                            .FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkSecretLevelId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                            attachment.LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                            {
                                NameAr = secretLevel.NameAr,
                                NameEn = secretLevel.NameEn
                            };
                            var attachmentType = attachmentTypes?.LookUpData?.FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkAttachmentTypeId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
                            attachment.LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                            {
                                NameAr = attachmentType.NameAr,
                                NameEn = attachmentType.NameEn
                            };
                        }
                    }
                }

                return Result<GetCaseStageByNewsPaperIdsResponse>.Success(new GetCaseStageByNewsPaperIdsResponse
                {
                    Dto = caseStages
                });
            }
            catch (Exception ex)
            {
                return Result<GetCaseStageByNewsPaperIdsResponse>.Error(_sharedLocalizer["ErrorOccurred"] + ": " + ex.Message);
            }
        }

        string GetUserFullName(Guid? userId, List<ResponseGetUserById>? responseGetUserByIds)
        {
            if (userId == null)
            {
                return null;
            }

            var userData = responseGetUserByIds?.Where(x => x.UserId.ToLower() == userId.ToString().ToLower()).FirstOrDefault();
            var userName = userData != null
                ? $"{userData.FirstName} {userData.SecondName} {userData.ThirdName} {userData.FourthName}"
                : null;

            return userName;
        }

        private void CaseStageSessionAttachment(CaseStageSessionAttachmentDto attachment, ResponseLookUpList responseLookUpList)
        {
            var attachmentType = responseLookUpList.LookUpData?.FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkAttachmentTypeId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
            attachment.LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
            {
                NameAr = attachmentType.NameAr,
                NameEn = attachmentType.NameEn
            };
        }

        private void CaseStageSessionsecretLevel(CaseStageSessionAttachmentDto attachment, ResponseLookUpSecertLevelList responseLookUpList)
        {
            var secretLevel = responseLookUpList?.LookUpData?.FirstOrDefault(x => x.Id.ToString().Equals(attachment.LkSecretLevelId?.ToString()?.ToLower(), StringComparison.OrdinalIgnoreCase));
            attachment.LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
            {
                NameAr = secretLevel.NameAr,
                NameEn = secretLevel.NameEn
            };
        }

        private List<Guid?>? GetLkAttachmentTypeIds(List<GetCaseStageByCaseIdDto> caseStages)
        {
            var caseStageSessions = caseStages
               .SelectMany(cs => cs.CaseStageSessions);

            var caseNewsPapersCaseStageSessions = caseStages
                .SelectMany(cs => cs.CaseStageSessions)
                .SelectMany(a => a.CaseNewsPapers);

            var caseNewsPapers = caseStages
              .SelectMany(a => a.CaseNewsPapers);

            var allLkAttachmentTypeIds = caseStageSessions
                .Select(s => s.SessionReport)
                .Where(sr => sr != null)
                .SelectMany(sr => sr.Attachments)
                .SelectMany(sr => sr.Attachments)
                .Select(a => a.LkAttachmentTypeId)

                .Union(caseStageSessions
                    .SelectMany(sr => sr.CaseStageSessionAttachments)
                    .SelectMany(sr => sr.Attachments)
                    .Select(a => a.LkAttachmentTypeId))

                .Union(caseNewsPapersCaseStageSessions != null && caseNewsPapersCaseStageSessions.Any() ?
                    caseNewsPapersCaseStageSessions
                        .SelectMany(n => n.CaseNewsPaperAttachments)
                        .SelectMany(a => a.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())
                .Union(caseNewsPapersCaseStageSessions != null && caseNewsPapersCaseStageSessions.Any() ?
                    caseNewsPapersCaseStageSessions
                        .SelectMany(n => n.MainNewsPaperReplies)
                        .SelectMany(a => a.CaseNewsPaperAttachments)
                        .SelectMany(sr => sr.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())
                .Union(caseNewsPapersCaseStageSessions != null && caseNewsPapersCaseStageSessions.Any() ?
                    caseNewsPapersCaseStageSessions
                        .SelectMany(n => n.ReplyNewsPaperReplies)
                        .SelectMany(a => a.CaseNewsPaperAttachments)
                        .SelectMany(sr => sr.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())

                .Union(caseNewsPapers != null && caseNewsPapers.Any() ?
                    caseNewsPapers
                        .SelectMany(n => n.CaseNewsPaperAttachments)
                        .SelectMany(a => a.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())
                .Union(caseNewsPapers != null && caseNewsPapers.Any() ?
                    caseNewsPapers
                        .SelectMany(n => n.MainNewsPaperReplies)
                        .SelectMany(a => a.CaseNewsPaperAttachments)
                        .SelectMany(sr => sr.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())
                .Union(caseNewsPapers != null && caseNewsPapers.Any() ?
                    caseNewsPapers
                        .SelectMany(n => n.ReplyNewsPaperReplies)
                        .SelectMany(a => a.CaseNewsPaperAttachments)
                        .SelectMany(sr => sr.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())

                .Union(caseStages.SelectMany(cs => cs.CaseStageAttachments)
                    .SelectMany(csa => csa.Attachments)
                    .Select(a => a.LkAttachmentTypeId))
                .Where(id => id != null)
                .ToList();

            return allLkAttachmentTypeIds;
        }
    }
}
