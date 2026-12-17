using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos;
using AngleSharp.Dom;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId
{
    public class GetCaseStageByCaseIdHandler : IRequestHandler<GetCaseStageByCaseIdQuery, Result<GetCaseStageByCaseIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly IUserClient _userClient;
        private readonly IValidator<GetCaseStageByCaseIdRequest> _validator;
        public Guid _loggedInUserId;

        public GetCaseStageByCaseIdHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            LookUpsService.LookUpsServiceClient lookUpsServiceProto,
            IUserClient userClient,
            IHttpContextAccessor _httpContextAccessor,
            IValidator<GetCaseStageByCaseIdRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _lookUpsServiceProto = lookUpsServiceProto;
            _userClient = userClient;
            _validator = validator;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        }

        /// <summary>
        /// Retrieves all case stages for a given case ID, including pleading stage details and court information.
        /// </summary>
        public async Task<Result<GetCaseStageByCaseIdResponse>> Handle(GetCaseStageByCaseIdQuery request, CancellationToken cancellationToken)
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
                var validationResult = await _validator.ValidateAsync(request.Request, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return Result<GetCaseStageByCaseIdResponse>.Error(
                        new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
                }

                var caseStages = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                    .GetAllAsNoTracking(x => x.State != State.Deleted && x.CaseId == request.Request.CaseId &&
                                           (x.LkCaseStatus.LkCaseStatusType != LkCaseStatusType.Requset ||
                                            (x.LkCaseStatus.LkCaseStatusType == LkCaseStatusType.Requset &&
                                            !x.Case.CaseStages.Select(o => o.ParentCaseStageId).Contains(x.Id))) &&
                                            (x.IsExecution == request.Request.IsExecution || request.Request.IsExecution == null))
                    .AsSplitQuery()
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
                        CaseStageExecution = x.CaseStageExecutions.Where(c => c.State != State.Deleted).Select(c => new CaseStageExecutionDto
                        {
                            IsExecution = c.IsExecution,
                            CreatedOn = c.CreatedOn
                        }).FirstOrDefault(),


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
                            SessionReport =  s.SessionReport.Where(r => r.State != State.Deleted).Select( a => new SessionReportDto
                            {
                                Id = a.Id,
                                SessionResult = a.SessionResult,
                                JudmentStatus = a.JudmentStatus,
                                ReturnCaseDuration = a.ReturnCaseDuration,
                                CaseResult = a.CaseResult,
                                CaseStageSessionId = a.CaseStageSessionId,
                                IsAttended = a.IsAttended,
                                JudgmentComment = a.JudgmentComment,
                                Notes = a.Notes,
                                CreatedOn = a.CreatedOn,
                                SummeryJudgmenType = a.SummeryJudgmenType,
                                Reason = a.Reason,
                                Attachments = a.SessionReportAttachments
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
                            }).FirstOrDefault(),
                            CaseNewsPapers = s.CaseNewsPapers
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
                            CurrentTeamMember = o.CaseTeamMember.UserId,
                            SourceType = o.SourceType,
                            CaseNewsPaperDepartments = o.CaseNewsPaperDepartments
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
                                                                                    .Where(r => r.State != State.Deleted)
                                                                                    .Select(r => new CaseNewsPaperFieldOptinDto
                                                                                    {
                                                                                        CaseNewsPaperFieldOptinID = r.Id,
                                                                                        CaseNewsPaperFieldOptinIdentity = r.CaseNewsPaperFieldId
                                                                                    })
                                                                                    .ToList()
                                                                            })
                                                                            .ToList()
                                                                    })
                                                                    .ToList(),
                            ExecutionProccess = o.ExecutionProccess == null ? null : new ExecutionProccessDto
                            {
                                Id = o.ExecutionProccess.Id,
                                NameAr = o.ExecutionProccess.NameAr,
                                NameEn = o.ExecutionProccess.NameEn
                            },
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
                                    ExecutionProccess = rp.ExecutionProccess == null ? null : new ExecutionProccessDto
                                    {
                                        Id = rp.ExecutionProccess.Id,
                                        NameAr = rp.ExecutionProccess.NameAr,
                                        NameEn = rp.ExecutionProccess.NameEn
                                    },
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
                                    ExecutionProccess = rp.ExecutionProccess == null ? null : new ExecutionProccessDto
                                    {
                                        Id = rp.ExecutionProccess.Id,
                                        NameAr = rp.ExecutionProccess.NameAr,
                                        NameEn = rp.ExecutionProccess.NameEn
                                    },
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

                        CaseNewsPapers = x.CaseNewsPapers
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
                                                           TemplateContetn = n.Description,
                                                           CaseNewsPaperDepartments = n.CaseNewsPaperDepartments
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
                                                           ExecutionProccess = n.ExecutionProccess == null ? null : new ExecutionProccessDto
                                                           {
                                                               Id = n.ExecutionProccess.Id,
                                                               NameAr = n.ExecutionProccess.NameAr,
                                                               NameEn = n.ExecutionProccess.NameEn
                                                           },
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
                                    ExecutionProccess = rp.ExecutionProccess == null ? null : new ExecutionProccessDto
                                    {
                                        Id = rp.ExecutionProccess.Id,
                                        NameAr = rp.ExecutionProccess.NameAr,
                                        NameEn = rp.ExecutionProccess.NameEn
                                    },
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
                                    ExecutionProccess = rp.ExecutionProccess == null ? null : new ExecutionProccessDto
                                    {
                                        Id = rp.ExecutionProccess.Id,
                                        NameAr = rp.ExecutionProccess.NameAr,
                                        NameEn = rp.ExecutionProccess.NameEn
                                    },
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


                        CourtReply = x.CaseNewsPapers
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
                            TemplateContetn = n.Description,
                            CaseNewsPaperDepartments = n.CaseNewsPaperDepartments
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
                            ExecutionProccess = n.ExecutionProccess == null ? null : new ExecutionProccessDto
                            {
                                Id = n.ExecutionProccess.Id,
                                NameAr = n.ExecutionProccess.NameAr,
                                NameEn = n.ExecutionProccess.NameEn
                            },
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
                    return Result<GetCaseStageByCaseIdResponse>.Success(null);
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

                var caseMembers = allTeamMembers.Where(x => x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main)
                    .ToList() ?? new List<_4EPlatform.Domain.Models.CaseModels.CaseTeamMember>();

                var caseMemberIds = caseMembers.Select(i => i.UserId).Distinct().ToList();

                var membersData = await _userClient.GetUsersByIds(caseMemberIds?.Select(x => x.ToString())?.ToList());

                var vacationDtos = await _userClient.GetNexVacationsByUserIds(caseMemberIds.Select(a => a.GetValueOrDefault()).ToList());
                var vacationDict = vacationDtos?
                  .Where(x => Guid.TryParse(x.UserId, out _))
                  .ToDictionary(x => Guid.Parse(x.UserId), x => x);

                StageTeamMemberType stageTeamMemberType = request.Request.IsExecution == true ? StageTeamMemberType.Execution : StageTeamMemberType.Pleading;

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
                          vacationDtos = vacationDict!.TryGetValue(a.UserId!.Value, out var vacation) ? vacation : null
                      })
                      .ToList();
                    }

                    item.CurrentTeamMemberType = allTeamMembers.FirstOrDefault(x => x.UserId == _loggedInUserId)?.TeamMemberType;
                    item.TeamMemberType = allTeamMembers.FirstOrDefault(x => x.UserId == _loggedInUserId)?.TeamMemberType;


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


                        foreach (var CaseNewsPaper in session?.CaseNewsPapers)
                        {
                            foreach (var attachment in CaseNewsPaper.CaseNewsPaperAttachments?.SelectMany(a => a.Attachments))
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
                            foreach (var attachment in CaseNewsPaper?.ReplyNewsPaperReplies?.SelectMany(r => r.CaseNewsPaperAttachments).SelectMany(a => a.Attachments))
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
                            foreach (var attachment in CaseNewsPaper?.MainNewsPaperReplies?.SelectMany(r => r.CaseNewsPaperAttachments).SelectMany(a => a.Attachments))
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

                        attachment.LkAttachmentType = attachmentType == null ? null :
                            new LkAttachmentTypeDto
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

                return Result<GetCaseStageByCaseIdResponse>.Success(new GetCaseStageByCaseIdResponse
                {
                    Dto = caseStages
                });
            }
            catch (Exception ex)
            {
                return Result<GetCaseStageByCaseIdResponse>.Error(_sharedLocalizer["ErrorOccurred"] + ": " + ex.Message);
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
            var CaseStageSessions = caseStages
               .SelectMany(cs => cs.CaseStageSessions);

            var CaseNewsPapersCaseStageSessions = caseStages
                .SelectMany(cs => cs.CaseStageSessions)
                .SelectMany(a => a.CaseNewsPapers);

            var CaseNewsPapers = caseStages
              .SelectMany(a => a.CaseNewsPapers);

            var allLkAttachmentTypeIds = CaseStageSessions
                .Select(s => s.SessionReport)
                .Where(sr => sr != null)
                .SelectMany(sr => sr.Attachments)
                .SelectMany(sr => sr.Attachments)
                .Select(a => a.LkAttachmentTypeId)

                .Union(CaseStageSessions
                    .SelectMany(sr => sr.CaseStageSessionAttachments)
                    .SelectMany(sr => sr.Attachments)
                    .Select(a => a.LkAttachmentTypeId))

                .Union(CaseNewsPapersCaseStageSessions != null && CaseNewsPapersCaseStageSessions.Any() ?
                    CaseNewsPapersCaseStageSessions
                        .SelectMany(n => n.CaseNewsPaperAttachments)
                        .SelectMany(a => a.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())
                .Union(CaseNewsPapersCaseStageSessions != null && CaseNewsPapersCaseStageSessions.Any() ?
                    CaseNewsPapersCaseStageSessions
                        .SelectMany(n => n.MainNewsPaperReplies)
                        .SelectMany(a => a.CaseNewsPaperAttachments)
                        .SelectMany(sr => sr.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())
                .Union(CaseNewsPapersCaseStageSessions != null && CaseNewsPapersCaseStageSessions.Any() ?
                    CaseNewsPapersCaseStageSessions
                        .SelectMany(n => n.ReplyNewsPaperReplies)
                        .SelectMany(a => a.CaseNewsPaperAttachments)
                        .SelectMany(sr => sr.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())

                .Union(CaseNewsPapers != null && CaseNewsPapers.Any() ?
                    CaseNewsPapers
                        .SelectMany(n => n.CaseNewsPaperAttachments)
                        .SelectMany(a => a.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())
                .Union(CaseNewsPapers != null && CaseNewsPapers.Any() ?
                    CaseNewsPapers
                        .SelectMany(n => n.MainNewsPaperReplies)
                        .SelectMany(a => a.CaseNewsPaperAttachments)
                        .SelectMany(sr => sr.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())
                .Union(CaseNewsPapers != null && CaseNewsPapers.Any() ?
                    CaseNewsPapers
                        .SelectMany(n => n.ReplyNewsPaperReplies)
                        .SelectMany(a => a.CaseNewsPaperAttachments)
                        .SelectMany(sr => sr.Attachments)
                        .Select(a => a.LkAttachmentTypeId) : Enumerable.Empty<Guid?>())

                .Union(caseStages.SelectMany(cs => cs.CaseStageAttachments)
                    .SelectMany(csa => csa.Attachments)
                    .Select(a => a.LkAttachmentTypeId))
                .Where(id => id != null) // Remove nulls if needed
                .ToList();

            return allLkAttachmentTypeIds;
        }


    }
}
