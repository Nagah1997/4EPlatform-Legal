using AngleSharp.Dom;
using System.Linq.Expressions;


namespace _4EPlatform.Application.Features.Attachmets.Query.GetAllRelatedAttachmentsByCaseId
{
    /// <summary>
    /// Retrieves all attachments for a given case, including:
    /// - Case-level attachments
    /// - Stage attachments not linked to sessions
    /// - Sessions and their attachments
    /// 
    /// Access is checked based on case team membership and user's secret level.
    /// </summary>
    /// <param name="request">Query containing the CaseId</param>
    /// <returns>
    /// Result containing case attachments, stages with stage attachments, and sessions with their attachments.
    /// Returns NotFound or NotAuthorized if the case doesn't exist or the user lacks access.
    /// </returns>
    public class GetAllRelatedAttachmentsByCaseIdHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        IHttpContextAccessor _httpContextAccessor,
        IUserClient _userClient,
        ILookupClient _lookupClient, LookUpsService.LookUpsServiceClient _lookUpsServiceProto)
        : IRequestHandler<GetAllRelatedAttachmentsByCaseIdQuery, Result<GetAllRelatedAttachmentsByCaseIdResponse>>
    {
        private readonly Guid _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        private ResponsePagination _ResponsePagination = new ResponsePagination();

        public async Task<Result<GetAllRelatedAttachmentsByCaseIdResponse>> Handle(GetAllRelatedAttachmentsByCaseIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var caseData = await _unitOfWork.Repository<Case>()
                    .GetAllAsNoTracking(x => x.Id == request.CaseId)
                    .Select(x => new { x.Id, x.LKSecertLevelId })
                    .FirstOrDefaultAsync(cancellationToken);

                if (caseData == null)
                    return Result<GetAllRelatedAttachmentsByCaseIdResponse>
                        .Success(new GetAllRelatedAttachmentsByCaseIdResponse() { }, _sharedLocalizer["RetrievedSuccessfully"]);

                var secretLevels = await _lookUpsServiceProto.GetAllSecretLevelAsync(
                    new RequestedLookUpAll { }, cancellationToken: cancellationToken);

                #region Authorization

                var isTeamMember = await _unitOfWork.Repository<CaseTeamMember>()
                    .GetAllAsNoTracking(x =>
                        x.CaseId == request.CaseId &&
                        x.UserId == _loggedInUserId)
                    .AnyAsync(cancellationToken);

                if (!isTeamMember)
                {
                    var secertLevelList = await _lookupClient.GetAllSecretLevelAsync();

                    var userSecretLevelIds =
                        await _userClient.GetUserSercertLevelIdsById(_loggedInUserId.ToString());

                    var userSecretLevelIndex = secertLevelList
                        .Where(x => userSecretLevelIds.Contains(x.Id))
                        .Select(x => x.Index)
                        .FirstOrDefault();

                    var caseSecretLevelData = secertLevelList
                        .FirstOrDefault(x => x.Id == caseData.LKSecertLevelId.ToString());

                    if (caseSecretLevelData == null)
                        return Result<GetAllRelatedAttachmentsByCaseIdResponse>
                            .Error(_sharedLocalizer["NotFound"]);

                    if (caseSecretLevelData.Index > userSecretLevelIndex)
                        return Result<GetAllRelatedAttachmentsByCaseIdResponse>
                            .Error(_sharedLocalizer["NotAuthorized"]);
                }

                #endregion

                #region Filters

                var fromDate = request.Request.FromDate?.Date;
                var toDate = request.Request.ToDate?.Date;

                Expression<Func<AttachmentCase, bool>> caseAttachmentFilter = x =>
                    x.CaseId == request.CaseId &&
                    (request.Request.SourceType == null) &&
                    (fromDate == null || x.CreatedOn.Date >= fromDate) &&
                    (toDate == null || x.CreatedOn.Date <= toDate);

                Expression<Func<CaseStageAttachment, bool>> stageAttachmentFilter = x =>
                    (x.CaseStageSessionId == null) &&
                    (request.Request.SourceType == null || x.SourceType == request.Request.SourceType) &&
                    (fromDate == null || x.CreatedOn.Date >= fromDate) &&
                    (toDate == null || x.CreatedOn.Date <= toDate);

                Expression<Func<Domain.Models.CaseModels.CaseStageAttachment, bool>> sessionAttachmentFilter = x =>
                    (request.Request.SourceType == null || x.SourceType == request.Request.SourceType) &&
                    (fromDate == null || x.CreatedOn.Date >= fromDate) &&
                    (toDate == null || x.CreatedOn.Date <= toDate);


                Expression<Func<SessionReportAttachment, bool>> sessionReportAttachmentFilter = x =>
                   (request.Request.SourceType == null || request.Request.SourceType == SourceType.BOG || request.Request.SourceType == SourceType.Court) &&
                   (fromDate == null || x.CreatedOn.Date >= fromDate) &&
                   (toDate == null || x.CreatedOn.Date <= toDate);

                Expression<Func<Domain.Models.CaseNewsPaperModels.CaseNewsPaper, bool>> CaseNewsPaperFilter = x => x.FilePath != null &&
                (request.Request.SourceType == null || x.SourceType == request.Request.SourceType) &&
                (fromDate == null || x.CreatedOn.Date >= fromDate) &&
                (toDate == null || x.CreatedOn.Date <= toDate);

                #endregion

                #region Case Attachments

                var secretLevelDict = secretLevels.LookUpData
                    .ToDictionary(
                        x => Guid.Parse(x.Id),
                        x => new GetAllRelatedAttachmentsByCaseIdLKSecertLevelDto
                        {
                            Id = Guid.Parse(x.Id),
                            NameAr = x.NameAr,
                            NameEn = x.NameEn
                        });

                GetAllRelatedAttachmentsByCaseIdLKSecertLevelDto? caseSecretLevelDto = null;
                if (caseData.LKSecertLevelId.HasValue && secretLevelDict.TryGetValue(caseData.LKSecertLevelId.Value, out var secLevel))
                {
                    caseSecretLevelDto = secLevel;
                }

                var caseAttachments = await _unitOfWork.Repository<AttachmentCase>()
                    .GetAllAsNoTracking(caseAttachmentFilter, request.Request.PageNumber, request.Request.PageSize, ref _ResponsePagination)
                    .Select(x => new GetAllRelatedAttachmentsByCaseIdDto
                    {
                        Id = x.Id,
                        FileName = x.FileName,
                        Name = x.Name,
                        FileUrl = x.FileUrl,
                        AttachmentTypeId = x.LkAttachmentTypeId,
                        CaseAttachmentType = x.CaseAttachmentType,
                        IsAttachmentMain = x.IsAttachmentMain,
                        UrlType = x.UrlType,
                        Description = x.Description,
                        Note = x.Note,
                        CreatedBy = x.CreatedBy,
                        CreatedOn = x.CreatedOn,
                        LkSecretLevelId = x.LkSecretLevelId
                    })
                    .ToListAsync(cancellationToken);

                var caseLevelNewspapers = await _unitOfWork.Repository<Domain.Models.CaseNewsPaperModels.CaseNewsPaper>()
                    .GetAllAsNoTracking(x =>
                        x.CaseId == request.CaseId &&
                        x.CaseStageId == null &&
                        x.FilePath != null &&
                        (request.Request.SourceType == null || x.SourceType == request.Request.SourceType) &&
                        (fromDate == null || x.CreatedOn.Date >= fromDate) &&
                        (toDate == null || x.CreatedOn.Date <= toDate))
                    .Select(a => new GetAllRelatedAttachmentsByCaseIdDto
                    {
                        Id = a.Id,
                        FileName = a.Name,
                        Name = a.Name,
                        FileUrl = a.FilePath,
                        Description = a.Description,
                        SourceType = a.SourceType,
                        CreatedBy = a.CreatedBy,
                        CreatedOn = a.CreatedOn,
                        LkSecretLevelId = caseData.LKSecertLevelId,
                        LKSecertLevel = caseSecretLevelDto
                    })
                    .ToListAsync(cancellationToken);

                caseAttachments.AddRange(caseLevelNewspapers);

                #endregion

                #region Stages

                var stages = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                    .GetAllAsNoTracking(x =>
                        x.CaseId == request.CaseId &&
                        (
                            x.CaseStageAttachments.Any(a =>
                                a.CaseStageSessionId == null &&
                                (request.Request.SourceType == null || a.SourceType == request.Request.SourceType) &&
                                (fromDate == null || a.CreatedOn.Date >= fromDate) &&
                                (toDate == null || a.CreatedOn.Date <= toDate))
                            ||
                            x.CaseStageSessions.Any(s =>
                                s.CaseStageAttachments.Any(a =>
                                    (request.Request.SourceType == null || a.SourceType == request.Request.SourceType) &&
                                    (fromDate == null || a.CreatedOn.Date >= fromDate) &&
                                    (toDate == null || a.CreatedOn.Date <= toDate)))

                             ||
                            x.CaseStageSessions.SelectMany(a=>a.SessionReport).Any(s =>
                                s.SessionReportAttachments.Any(a => 
                                    (request.Request.SourceType == null || request.Request.SourceType == SourceType.BOG || request.Request.SourceType == SourceType.Court) &&
                                    (fromDate == null || a.CreatedOn.Date >= fromDate) &&
                                    (toDate == null || a.CreatedOn.Date <= toDate)))
                            ||
                            x.CaseNewsPapers.Any(a => a.FilePath != null &&

                                    (request.Request.SourceType == null || a.SourceType == request.Request.SourceType) &&
                                    (fromDate == null || a.CreatedOn.Date >= fromDate) &&
                                    (toDate == null || a.CreatedOn.Date <= toDate))

                        ),
                        request.Request.PageNumber, request.Request.PageSize, ref _ResponsePagination)
                    .Select(stage => new CaseStageDto
                    {
                        CaseStageId = stage.Id,
                        CaseNumber = stage.CaseNumber,
                        LkCaseStatusId = stage.LkCaseStatusId,
                        LkCaseStatusNameAr = stage.LkCaseStatus.NameAr,
                        LkCaseStatusNameEn = stage.LkCaseStatus.NameEn,
                        LKPleadingStageId = stage.LKPleadingStageId,
                        LKPleadingStageNameAr = stage.LKPleadingStage.NameAr,
                        LKPleadingStageNameEn = stage.LKPleadingStage.NameEn,

                        AttachmentsCount =
                            stage.CaseStageAttachments
                                .AsQueryable()
                                .Where(stageAttachmentFilter)
                                .Count()
                            +
                            stage.CaseStageSessions
                                .SelectMany(x => x.CaseStageAttachments)
                                .AsQueryable()
                                .Where(sessionAttachmentFilter)
                                .Count()
                        +
                        stage.CaseStageSessions
                                .SelectMany(x => x.CaseNewsPapers)
                                .AsQueryable()
                                .Where(CaseNewsPaperFilter)
                                .Count()
                               
                                + 
                                stage.CaseStageSessions
                                .SelectMany(x => x.SessionReport)
                                .SelectMany(a=>a.SessionReportAttachments)
                                .AsQueryable()
                                .Where(sessionReportAttachmentFilter)
                                .Count()
                                +
                            stage.CaseNewsPapers.AsQueryable()
                            .Where(CaseNewsPaperFilter).Count()
                            
                                ,

                        StageAttachments = stage.CaseStageAttachments
                            .AsQueryable()
                            .Where(stageAttachmentFilter)
                            .Select(a => new GetAllRelatedAttachmentsByCaseIdDto
                            {
                                Id = a.Id,
                                FileName = a.FileName,
                                Name = a.Name,
                                FileUrl = a.FileUrl,
                                AttachmentTypeId = a.LkAttachmentTypeId,
                                Description = a.Description,
                                Note = a.Note,
                                CreatedBy = a.CreatedBy,
                                CreatedOn = a.CreatedOn,
                                SourceType = a.SourceType,
                                LkSecretLevelId = a.LkSecretLevelId
                            }).ToList(),

                        Sessions = stage.CaseStageSessions
                            .Select(session => new CaseSessionDto
                            {
                                SessionId = session.Id,
                               
                                SessionAttachments = session.CaseStageAttachments
                                    .AsQueryable()
                                    .Where(sessionAttachmentFilter)
                                    .Select(att => new GetAllRelatedAttachmentsByCaseIdDto
                                    {
                                        Id = att.Id,
                                        FileName = att.FileName,
                                        Name = att.Name,
                                        FileUrl = att.FileUrl,
                                        AttachmentTypeId = att.LkAttachmentTypeId,
                                        Description = att.Description,
                                        Note = att.Note,
                                        CreatedOn = att.CreatedOn,
                                        CreatedBy = att.CreatedBy,
                                        SourceType = att.SourceType,
                                        LkSecretLevelId = att.LkSecretLevelId
                                    }).ToList(),
                               
                                SessionReportAttachment=
                                session.SessionReport
                                .SelectMany(sr=>sr.SessionReportAttachments)
                                .AsQueryable()
                                .Where(sessionReportAttachmentFilter)
                                .Select(sr=>
                                new GetAllRelatedAttachmentsByCaseIdDto
                                {
                                    Id = sr.Id,
                                    FileName = sr.FileName,
                                    Name = sr.Name,
                                    FileUrl = sr.FileUrl,
                                    AttachmentTypeId = sr.LkAttachmentTypeId,
                                    Description = sr.Description,
                                    Note = sr.Note,
                                    CreatedOn = sr.CreatedOn,
                                    CreatedBy = sr.CreatedBy,
                                    SourceType = SourceType.BOG,
                                    LkSecretLevelId = sr.LkSecretLevelId
                                }).ToList()
                            })
                            .Where(s => s.SessionAttachments.Any()||s.SessionReportAttachment.Any())
                            .ToList(),

                        CaseNewsPaperFile = stage.CaseNewsPapers
                            .AsQueryable()
                            .Where(CaseNewsPaperFilter)
                            .Select(a => new CaseNewsPaperFileDto
                            {
                                FileUrl = a.FilePath,
                                CreatedOn = a.CreatedOn,
                                CreatedBy = a.CreatedBy,
                                SourceType = a.SourceType,
                                CaseNewsPaperType = a.CaseNewsPaperType
                            }).ToList()


                    })
                    .ToListAsync(cancellationToken);

                #endregion

                #region Map Users

                var userIds = new List<string>();
                userIds.AddRange(caseAttachments.Select(a => a.CreatedBy.ToString()));
                userIds.AddRange(stages.SelectMany(x => x.StageAttachments).Select(a => a.CreatedBy.ToString()));
                userIds.AddRange(stages.SelectMany(x => x.CaseNewsPaperFile).Select(a => a.CreatedBy.ToString()));

                userIds.AddRange(stages.SelectMany(x => x.Sessions)
                    .SelectMany(x => x.SessionAttachments)
                    .Select(a => a.CreatedBy.ToString()));

                userIds.AddRange(stages.SelectMany(x => x.Sessions)
                  .SelectMany(x => x.SessionReportAttachment)
                  .Select(a => a.CreatedBy.ToString()));

                var users = await _userClient.GetUsersByIds(userIds.Distinct().ToList());

                var userDict = users.ToDictionary(
                    u => u.UserId,
                    u => new UserInfoDto
                    {
                        FullName = $"{u.FirstName} {u.SecondName} {u.ThirdName} {u.FourthName}",
                        Image = u.ImgUrl
                    },
                    StringComparer.OrdinalIgnoreCase);

                #endregion

                #region Map Attachment Types

                var attchmenttypeIds = new List<string>();
                attchmenttypeIds.AddRange(caseAttachments.Where(a => a.AttachmentTypeId.HasValue).Select(a => a.AttachmentTypeId.Value.ToString()));
                attchmenttypeIds.AddRange(stages.SelectMany(x => x.StageAttachments).Where(a => a.AttachmentTypeId.HasValue).Select(a => a.AttachmentTypeId.Value.ToString()));
                attchmenttypeIds.AddRange(stages.SelectMany(x => x.Sessions)
                    .SelectMany(x => x.SessionAttachments)
                    .Where(a => a.AttachmentTypeId.HasValue)
                    .Select(a => a.AttachmentTypeId.Value.ToString()));

                attchmenttypeIds.AddRange(stages.SelectMany(x => x.Sessions)
                  .SelectMany(x => x.SessionReportAttachment)
                  .Where(a => a.AttachmentTypeId.HasValue)
                  .Select(a => a.AttachmentTypeId.Value.ToString()));

                var distinctAttachmentTypeIds = attchmenttypeIds.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();

                var attchmenttype = distinctAttachmentTypeIds.Any()
                    ? await _lookupClient.GetListLkAttachmentTypeAsync(distinctAttachmentTypeIds)
                    : new List<ResponseGetLookUpById>();

                var attchmenttypeDict = attchmenttype.ToDictionary(
                    u => u.Id,
                    u => new AttchmentTypeInfoDto
                    {
                        NameAr = u.NameAr,
                        NameEn = u.NameEn,
                    },
                    StringComparer.OrdinalIgnoreCase);

                #endregion

                #region Mapping

                MapUserFullNamesForDto(caseAttachments, userDict);
                MapAttchmentTypeForDto(caseAttachments, attchmenttypeDict);
                MapSecretLevel(caseAttachments, secretLevelDict);

                foreach (var stage in stages)
                {
                    MapSecretLevel(stage.StageAttachments, secretLevelDict);
                    MapUserFullNamesForDto(stage.StageAttachments, userDict);
                    MapAttchmentTypeForDto(stage.StageAttachments, attchmenttypeDict);

                    foreach (var session in stage.Sessions)
                    {
                        MapSecretLevel(session.SessionAttachments, secretLevelDict);
                        MapUserFullNamesForDto(session.SessionAttachments, userDict);
                        MapAttchmentTypeForDto(session.SessionAttachments, attchmenttypeDict);

                        MapSecretLevel(session.SessionReportAttachment, secretLevelDict);
                        MapUserFullNamesForDto(session.SessionReportAttachment, userDict);
                        MapAttchmentTypeForDto(session.SessionReportAttachment, attchmenttypeDict);
                    }
                   

                    foreach (var newsPaper in stage.CaseNewsPaperFile)
                    {
                        userDict.TryGetValue(newsPaper.CreatedBy.ToString().ToLower(), out var user);
                        newsPaper.UserFullName = user?.FullName;
                        newsPaper.UserImage = user?.Image;

                        newsPaper.LkSecretLevelId = caseData.LKSecertLevelId;
                        newsPaper.LKSecertLevel = caseSecretLevelDto;
                    }
                }

                #endregion

                #region Search Filter

                var search = request.Request.Search?.Trim();

                var filteredCaseAttachments = string.IsNullOrEmpty(search)
                    ? caseAttachments
                    : caseAttachments
                        .Where(x => x.UserFullName?.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                        .ToList();

                var filteredStages = stages
                    .Select(stage => new CaseStageDto
                    {
                        CaseStageId = stage.CaseStageId,
                        CaseNumber = stage.CaseNumber,
                        LkCaseStatusId = stage.LkCaseStatusId,
                        LkCaseStatusNameAr = stage.LkCaseStatusNameAr,
                        LkCaseStatusNameEn = stage.LkCaseStatusNameEn,
                        LKPleadingStageId = stage.LKPleadingStageId,
                        LKPleadingStageNameAr = stage.LKPleadingStageNameAr,
                        LKPleadingStageNameEn = stage.LKPleadingStageNameEn,

                        StageAttachments = string.IsNullOrEmpty(search)
                            ? stage.StageAttachments
                            : stage.StageAttachments
                                .Where(x => x.UserFullName?.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                                .ToList(),

                        Sessions = stage.Sessions
                            .Select(session => new CaseSessionDto
                            {
                                SessionId = session.SessionId,
                                SessionAttachments = string.IsNullOrEmpty(search)
                                    ? session.SessionAttachments
                                    : session.SessionAttachments
                                        .Where(x => x.UserFullName?.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                                        .ToList(),

                                SessionReportAttachment = string.IsNullOrEmpty(search)
                                    ? session.SessionReportAttachment
                                    : session.SessionReportAttachment
                                        .Where(x => x.UserFullName?.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                                        .ToList()
                            })
                            .Where(s => string.IsNullOrEmpty(search) || s.SessionAttachments.Any() || s.SessionReportAttachment.Any())
                            .ToList(),

                        CaseNewsPaperFile = string.IsNullOrEmpty(search)
                            ? stage.CaseNewsPaperFile
                            : stage.CaseNewsPaperFile
                                .Where(x => x.UserFullName?.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                                .ToList(),
                        AttachmentsCount = stage.StageAttachments.Count +
                                           stage.Sessions.Sum(s => s.SessionAttachments.Count)+
                                           stage.Sessions.Sum(s => s.SessionReportAttachment.Count) +
                                           stage.CaseNewsPaperFile.Count
                    })
                    .Where(x => string.IsNullOrEmpty(search) ||
                                x.StageAttachments.Any() ||
                                x.Sessions.Any() ||
                                x.CaseNewsPaperFile.Any())
                    .ToList();

                #endregion

                return Result<GetAllRelatedAttachmentsByCaseIdResponse>
                    .Success(new GetAllRelatedAttachmentsByCaseIdResponse
                    {
                        CaseAttachments = filteredCaseAttachments,
                        CaseStages = filteredStages,
                        PageIndex = _ResponsePagination.PageIndex,
                        PageSize = _ResponsePagination.PageSize,
                        TotalItems = _ResponsePagination.TotalItems,
                        TotalPages = _ResponsePagination.TotalPages,
                    }, _sharedLocalizer["RetrivedSuccessfully"]);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void MapSecretLevel(List<GetAllRelatedAttachmentsByCaseIdDto> attachments, Dictionary<Guid, GetAllRelatedAttachmentsByCaseIdLKSecertLevelDto> dict)
        {
            foreach (var att in attachments)
            {
                if (att.LkSecretLevelId.HasValue &&
                    dict.TryGetValue(att.LkSecretLevelId.Value, out var sec))
                {
                    att.LKSecertLevel = sec;
                }
                else if (att.LKSecertLevel == null)
                {
                    att.LKSecertLevel = new GetAllRelatedAttachmentsByCaseIdLKSecertLevelDto();
                }
            }
        }
        private void MapUserFullNamesForDto(List<GetAllRelatedAttachmentsByCaseIdDto> attachments, Dictionary<string, UserInfoDto> userDict)
        {
            foreach (var att in attachments)
            {
                userDict.TryGetValue(att.CreatedBy.ToString().ToLower(), out var user);
                att.UserFullName = user?.FullName;
                att.UserImage = user?.Image;
            }
        }
        private void MapAttchmentTypeForDto(List<GetAllRelatedAttachmentsByCaseIdDto> attachments, Dictionary<string, AttchmentTypeInfoDto> attchmenttypeDict)
        {
            foreach (var att in attachments)
            {
                if (att.AttachmentTypeId.HasValue && attchmenttypeDict.TryGetValue(att.AttachmentTypeId.Value.ToString(), out var user))
                {
                    att.AttachmentTypeNameEn = user?.NameEn;
                    att.AttachmentTypeNameAr = user?.NameAr;
                }
            }
        }



        public class UserInfoDto
        {
            public string? FullName { get; set; }
            public string? Image { get; set; }
        }
        public class AttchmentTypeInfoDto
        {
            public string? NameAr { get; set; }
            public string? NameEn { get; set; }
        }
    }
}