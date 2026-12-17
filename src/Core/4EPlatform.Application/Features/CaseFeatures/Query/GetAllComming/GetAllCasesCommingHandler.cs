using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos;
using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using _4EPlatform.Application.IClientGrpc.Category;
using LinqKit;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming
{
    public class GetAllCasesCommingHandler(IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        IStudyCategoryClient _studyCategoryClient,
        IHttpContextAccessor _httpContextAccessor, UserProtoService.UserProtoServiceClient _userProto) : IRequestHandler<GetAllCasesCommingQuery, Result<GetAllCasesCommingResponse>>
    {
        private readonly Guid _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        private ResponsePagination _ResponsePagination = new ResponsePagination();
        /// <summary>
        /// Retrieves a paginated list of incoming cases assigned to the logged-in user
        /// where they are the active main team member currently in progress.
        /// </summary>
        public async Task<Result<GetAllCasesCommingResponse>> Handle(GetAllCasesCommingQuery request, CancellationToken cancellationToken)
        {

            try
            {

                var filter = FilterCases.BuildCaseFilter(request.Request)
                            .WithCommingFilters(request.Request);

                filter = filter.And(x =>
                    x.CaseTeamMembers.Any(tm =>
                        tm.UserId == _loggedInUser &&
                        tm.CaseMemberProgress == CaseMemberProgress.InProgress &&
                        tm.IsActive && tm.teamMemberChangeType == TeamMemberChangeType.Main) && x.CaseStatus != CaseStatus.Archived
                );

                var cases = _unitOfWork.Repository<Case>()
                        .GetAllAsNoTracking(filter, request.Request.PageNumber, request.Request.PageSize, ref _ResponsePagination, x => x.CreatedOn)
                        .AsSplitQuery()
                        .Select(x => new GetAllCasesCommingDto
                        {
                            Id = x.Id,

                            Code = x.CaseStages
                                .OrderByDescending(s => s.CreatedOn)
                                .Select(s => s.CaseNumber)
                                .FirstOrDefault(),

                            SummaryOfTheLawsuit = x.SummaryOfTheLawsuit,
                            Judgment = x.Judgment,
                            IsClaimed = x.IsClaimed,
                            CaseName = x.CaseName,

                            NewsPaperCaseStatus = x.CaseNewsPapers
                                .Where(n =>
                                    !n.IsFinished &&
                                    n.CaseTeamMemberId != null &&
                                    n.SourceType == SourceType.BOG)
                                .Select(n => n.CaseStatus)
                                .ToList(),

                            CaseStatuForCase = x.CaseStatus,

                            PleadingStatus = x.PleadingStatus,
                            ExecutionStatus = x.ExecutionStatus,
                            LawsuitDate = x.LawsuitDate,

                            // Current Team Member
                            CurrentTeamMemberType = x.CaseTeamMembers
                                .Where(m => m.UserId == _loggedInUser)
                                .Select(m => (TeamMemberType?)m.TeamMemberType)
                                .FirstOrDefault(),

                            // Current Owners
                            CurrentOwners = x.CaseTeamMembers
                                .Where(m =>
                                    m.CaseMemberProgress == CaseMemberProgress.InProgress &&
                                    m.IsActive)
                                .Select(co => new CurrentOwners
                                {
                                    CurrentOwnerId = co.UserId,
                                    CurrentOwnerType = (int?)co.TeamMemberType
                                })
                                .ToList(),

                            // Current Stage
                            currentPleadingStageDto = x.CaseStages
                                .Where(s =>
                                    s.CaseStageStatus == CaseStageStatus.Inprogress &&
                                    s.LKPleadingStage != null)
                                .OrderByDescending(s => s.Index)
                                .Select(a => new CurrentPleadingStageDto
                                {
                                    CurrentPleadingStageId = a.LKPleadingStageId,
                                    CurrentPleadingStageEn = a.LKPleadingStage.NameEn,
                                    CurrentPleadingStageAr = a.LKPleadingStage.NameAr,
                                })
                                .FirstOrDefault(),

                            // Current Case Status
                            currentCaseStatusDto = x.CaseStages
                                .Where(s =>
                                    s.CaseStageStatus == CaseStageStatus.Inprogress &&
                                    s.LkCaseStatus != null)
                                .OrderByDescending(s => s.Index)
                                .Select(a => new CurrentCaseStatusDto
                                {
                                    CurrentCaseStatusId = a.LkCaseStatusId,
                                    CaseStatusEn = a.LkCaseStatus.NameEn,
                                    CaseStatusAr = a.LkCaseStatus.NameAr,
                                })
                                .FirstOrDefault(),

                            // Case Direction
                            caseDirectionDto =
                                x.LKCourtType != null &&
                                x.LKCourtType.LKCaseDirection != null
                                    ? new CaseDirectionDto
                                    {
                                        CaseDirectionId = x.LKCourtType.LKCaseDirectionId,
                                        CaseDirectionEn = x.LKCourtType.LKCaseDirection.NameEn,
                                        CaseDirectionAr = x.LKCourtType.LKCaseDirection.NameAr,
                                    }
                                    : null,

                            // Court Type
                            courtTypeDto = x.LKCourtType != null
                                ? new CourtTypeDto
                                {
                                    CourtTypeId = x.LKCourtTypeId,
                                    CourtTypeEn = x.LKCourtType.NameEn,
                                    CourtTypeAr = x.LKCourtType.NameAr,
                                }
                                : null,

                            // Lawsuit Type
                            lawsuitTypeDto = x.LKLawsuitType != null
                                ? new LawsuitTypeDto
                                {
                                    LawsuitTypeId = x.LKLawsuitTypeId,
                                    LawsuitTypeEn = x.LKLawsuitType.NameEn,
                                    LawsuitTypeAr = x.LKLawsuitType.NameAr,
                                }
                                : null,

                            // Team Members
                            TeamMembers = x.CaseTeamMembers
                                .Select(tm => new CaseTeamMemberDto
                                {
                                    Id = tm.Id,
                                    UserId = tm.UserId,
                                    Index = tm.Index,
                                    TeamMemberType = tm.TeamMemberType,
                                    MemberWeight = tm.MemberWeight,
                                    IsActive = tm.IsActive,
                                    CaseMemberProgress = tm.CaseMemberProgress,
                                })
                                .ToList(),

                            // Case Persons
                            CasePerson = x.CasePersons
                                .Select(cp => new AllCasePersonDto
                                {
                                    Id = cp.Id,
                                    CasePersonType = cp.CasePersonType,
                                    Name = cp.Litigant != null ? cp.Litigant.Name : null,
                                    IdentityNumber = cp.Litigant != null ? cp.Litigant.IdentityNumber : null,
                                    PhoneNumber = cp.Litigant != null ? cp.Litigant.PhoneNumber : null
                                })
                                .ToList(),

                            // Categories
                            CaseCategories = x.CaseCategories
                                .Select(cc => new AllCaseCategoryDto
                                {
                                    CaseCategoryId = cc.CategoryId,
                                })
                                .ToList(),

                            // Is Deletion
                            isdelation = x.CaseStages.All(a => a.IsDeletion == true),

                            // Case Result
                            caseResult = x.CaseStages
                                .SelectMany(stage => stage.CaseStageSessions)
                                .SelectMany(session => session.SessionReport)
                                .OrderByDescending(report => report.CreatedOn)
                                .Select(report => report.CaseResult)
                                .FirstOrDefault(),

                            // Appeal
                            appelData = x.CaseStages
                                .Where(a =>
                                    a.LKPleadingStage != null &&
                                    a.LKPleadingStage.pleadingData == PleadingData.Appeal)
                                .OrderBy(a => a.CreatedOn)
                                .Select(st => new AppelData
                                {
                                    AppealDate = st.CreatedOn,
                                    AppealNumber = st.CaseNumber,
                                })
                                .FirstOrDefault(),

                            // Elementary
                            elementarydata = x.CaseStages
                                .Where(a =>
                                    a.LKPleadingStage != null &&
                                    a.LKPleadingStage.pleadingData == PleadingData.Elementary)
                                .OrderBy(a => a.CreatedOn)
                                .Select(st => new Elementarydata
                                {
                                    ElementaryDate = st.CreatedOn,
                                    ElementaryNumber = st.CaseNumber,
                                })
                                .FirstOrDefault(),

                            // High
                            highdata = x.CaseStages
                                .Where(a =>
                                    a.LKPleadingStage != null &&
                                    a.LKPleadingStage.pleadingData == PleadingData.High)
                                .OrderBy(a => a.CreatedOn)
                                .Select(st => new Highdata
                                {
                                    HighDate = st.CreatedOn,
                                    HighNumber = st.CaseNumber,
                                })
                                .FirstOrDefault(),

                            CaseDate = x.CreatedOn,

                            // Regulatory Duration
                            Regularperiod =
                                x.FromRegulatoryDuration.HasValue &&
                                x.ToRegulatoryDuration.HasValue
                                    ? x.ToRegulatoryDuration.Value - x.FromRegulatoryDuration.Value
                                    : null,

                            FromRegulatoryDuration = x.FromRegulatoryDuration,
                            ToRegulatoryDuration = x.ToRegulatoryDuration,

                            // Session And Time
                            sessionAndTime = x.CaseStages
                                .Where(a => a.State != State.Deleted)
                                .SelectMany(a => a.CaseStageSessions)
                                .Where(s =>
                                    s.State != State.Deleted &&
                                    s.sessionStatus != SessionStatus.Finished &&
                                    s.SessionDate > DateTime.Now)
                                .OrderByDescending(a => a.SessionDate)
                                .Select(a => new SessionAndTime
                                {
                                    SessionDate = a.SessionDate,
                                    SessionTime = a.SessionTime,
                                })
                                .FirstOrDefault(),

                            // Judgment Date
                            JudgmentDate = x.CaseStages
                                .Where(s => s.CaseStageSessions
                                    .Any(a => a.SessionReport
                                        .Any(r => r.SessionResult == SessionResult.Judgment)))
                                .OrderByDescending(s => s.CreatedOn)
                                .Select(s => (DateTime?)s.CreatedOn)
                                .FirstOrDefault(),

                            // Regulatory Duration Details
                            CaseByIdRegulatoryDurations = x.RegulatoryDuration != null
                                ? new CaseByIdRegulatoryDurationDto
                                {
                                    NameAr = x.RegulatoryDuration.NameAr,
                                    NameEn = x.RegulatoryDuration.NameEn,
                                    NumberOfDays = x.RegulatoryDuration.NumberOfDays,
                                    regulatoryDurationType = x.RegulatoryDuration.regulatoryDurationType,
                                }
                                : null,

                            // Judgment Comment
                            JudgmentComment = x.CaseStages
                                .SelectMany(s => s.CaseStageSessions)
                                .SelectMany(s => s.SessionReport)
                                .Where(r => r.SessionResult == SessionResult.Judgment)
                                .OrderByDescending(r => r.CreatedOn)
                                .Select(r => r.JudgmentComment)
                                .FirstOrDefault(),
                        })
                        .ToList();

                if (!cases.Any())
                    return Result<GetAllCasesCommingResponse>.Success(new GetAllCasesCommingResponse(), _sharedLocalizer["RetrievedSuccessfully"]);

                // ================= USERS =================

                var userIds = new RequestedUserList();

                var ids = cases
                    .SelectMany(x => x.TeamMembers.Select(tm => tm.UserId))
                    .Where(id => id != null)
                    .Select(id => id.ToString())
                    .ToList();

                ids.AddRange(
                    cases.SelectMany(x => x.CurrentOwners.Select(tm => tm.CurrentOwnerId))
                        .Where(id => id != null)
                        .Select(id => id.ToString())
                        );

                userIds.UserId.AddRange(ids.Distinct());


                var allUserData = await _userProto.GetListOfUsersAsync(userIds);


                var usersDict = allUserData?.UserData?
                    .Where(u => !string.IsNullOrEmpty(u.UserId))
                    .ToDictionary(u => u.UserId.ToLower(), u => u);

                var categoryIds = cases
                    .SelectMany(x => x.CaseCategories.Select(tm => tm.CaseCategoryId))
                    .Where(id => id != null)
                    .Select(id => id.ToString())
                    .ToList();
                var allcategoryData = await _studyCategoryClient.GetCategoriesByIds(categoryIds);

                var categpriesDict = allcategoryData?
                    .Where(u => !string.IsNullOrEmpty(u.Id))
                    .ToDictionary(u => u.Id.ToLower(), u => u);

                foreach (var item in cases)
                {
                    // Current Owner Data
                    foreach (var Owner in item.CurrentOwners)
                    {

                        var ownerKey = Owner.CurrentOwnerId?.ToString()?.ToLower();
                        if (ownerKey != null && usersDict != null && usersDict.TryGetValue(ownerKey, out var ownerUser))
                        {
                            Owner.CurrentOwnerName = ownerUser.UserName;
                            Owner.CurrentOwnerImg = ownerUser.ImgUrl;
                        }
                    }

                    // Team Members Names
                    foreach (var member in item.TeamMembers)
                    {
                        var memberKey = member.UserId?.ToString()?.ToLower();
                        if (memberKey != null && usersDict != null && usersDict.TryGetValue(memberKey, out var memberUser))
                            member.UserName = memberUser.UserName;
                    }
                    foreach (var category in item.CaseCategories)
                    {
                        var categoryKey = category.CaseCategoryId.ToString()?.ToLower();
                        if (categoryKey != null && categpriesDict != null && categpriesDict.TryGetValue(categoryKey, out var categoryData))
                        {
                            category.CaseCategoryEn = categoryData.NameEn;
                            category.CaseCategoryAr = categoryData.NameAr;
                        }
                    }

                    item.NewsPaperCaseStatus.Add(item.CaseStatuForCase);

                    item.CaseStatus = item.NewsPaperCaseStatus.Distinct().ToList();
                }

                // ================= RESPONSE =================

                var response = new GetAllCasesCommingResponse
                {
                    AllCases = cases,
                    PageIndex = _ResponsePagination.PageIndex,
                    PageSize = _ResponsePagination.PageSize,
                    TotalItems = _ResponsePagination.TotalItems,
                    TotalPages = _ResponsePagination.TotalPages,
                };
                return Result<GetAllCasesCommingResponse>.Success(
                    response, _sharedLocalizer["RetrievedSuccessfully"]);
            }
            catch (Exception ex)
            {
                return Result<GetAllCasesCommingResponse>.Error(_sharedLocalizer[$"ErrorWhileRetrievingData{ex.Message}"]);
            }

        }
    }
}
