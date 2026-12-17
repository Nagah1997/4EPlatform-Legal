using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos;
using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using _4EPlatform.Application.IClientGrpc.Category;
using LinqKit;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases
{
    public class GetAllArchiveCasesHandler(IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        IStudyCategoryClient _studyCategoryClient,
        IHttpContextAccessor _httpContextAccessor, UserProtoService.UserProtoServiceClient _userProto,
        UserRoleTypeService.UserRoleTypeServiceClient _userRole,
        LookUpsService.LookUpsServiceClient _lookUpsServiceProto) : IRequestHandler<GetAllArchiveCasesQuery, Result<GetAllArchiveCasesResponse>>
    {
        private readonly Guid _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        private ResponsePagination _ResponsePagination = new ResponsePagination();
        /// <summary>
        /// Retrieves a paginated list of archived cases accessible by the logged-in user,
        /// applying dynamic filters and respecting the user's secret level permissions.
        /// </summary>
        public async Task<Result<GetAllArchiveCasesResponse>> Handle(GetAllArchiveCasesQuery request, CancellationToken cancellationToken)
        {
            try
            {


                var SecretRequest = new RequestUsersById();
                SecretRequest.UserId.Add(_loggedInUser.ToString());
                var lkSerctids = _userRole.GetUserSecretLevelByIds(SecretRequest);

                var SecretIds = new ResponseGetListLKSecretUpToLoggin();

                if (lkSerctids.UserSecretLevels.Any())
                {
                    SecretIds = _lookUpsServiceProto.GetListLKSecretUpToLoggin(new RequestGetListLKSecretUpToLoggin { LKSecretId = lkSerctids.UserSecretLevels.FirstOrDefault().SecretLevels });

                }


                var secretGuids = SecretIds.LKSecretIds
                    .Where(s => !string.IsNullOrEmpty(s) && Guid.TryParse(s, out _))
                    .Select(Guid.Parse)
                    .ToList();

                var filter = FilterCases.BuildCaseFilter(request.Request)
                            .WithArchiveFilters(request.Request);

                filter = filter.And(c =>
                    c.CaseStatus == CaseStatus.Archived &&
                    (c.CaseTeamMembers.Any(a => a.UserId == _loggedInUser) ||
                     c.LKSecertLevelId == null ||
                     (c.LKSecertLevelId.HasValue && secretGuids.Contains(c.LKSecertLevelId.Value)))
                );

                var cases = _unitOfWork.Repository<Case>()
                 .GetAllAsNoTracking(filter, request.Request.PageNumber, request.Request.PageSize, ref _ResponsePagination, x => x.CreatedOn)
                 .AsSplitQuery()
                 .OrderByDescending(x => x.CreatedOn)
                 .Select(x => new GetAllArchiveCasesDto
                 {
                     Id = x.Id,
                     Code = x.CaseStages
                                .OrderByDescending(x => x.CreatedOn)
                                .Select(x => x.CaseNumber)
                                .FirstOrDefault(),
                     CaseName = x.CaseName,
                     Judgment = x.Judgment,
                     SummaryOfTheLawsuit = x.SummaryOfTheLawsuit,

                     IsClaimed = x.IsClaimed,
                     NewsPaperCaseStatus = x.CaseNewsPapers.Where(x => !x.IsFinished && x.CaseTeamMemberId != null && x.SourceType == SourceType.BOG).Select(x => x.CaseStatus).ToList(),
                     CaseStatuForCase = x.CaseStatus,
                     PleadingStatus = x.PleadingStatus,
                     ExecutionStatus = x.ExecutionStatus,
                     LawsuitDate = x.LawsuitDate,

                     CurrentTeamMemberType = x.CaseTeamMembers.Where(m => m.UserId == _loggedInUser).Select(m => (TeamMemberType?)m.TeamMemberType).FirstOrDefault(),                 //// المسؤول الحالي

                     CurrentOwners = x.CaseTeamMembers
                          .Where(m => m.CaseMemberProgress == CaseMemberProgress.InProgress && m.IsActive).Select(co => new CurrentOwners
                          {
                              CurrentOwnerId = co.UserId,
                              CurrentOwnerType = (int?)co.TeamMemberType
                          }).ToList(),

                     // Current Stage  آخر مرحلة ترافع
                     currentPleadingStageDto = x.CaseStages.Where(s => s.CaseStageStatus == CaseStageStatus.Inprogress && s.LKPleadingStage != null)
                                                            .OrderByDescending(s => s.Index)
                                                            .Select(a => new CurrentPleadingStageDto
                                                            {
                                                                CurrentPleadingStageId = a.LKPleadingStageId,
                                                                CurrentPleadingStageEn = a.LKPleadingStage.NameEn,
                                                                CurrentPleadingStageAr = a.LKPleadingStage.NameAr,
                                                            })
                                                            .FirstOrDefault(),
                     HaveExecutionStage = x.CaseStages
                         .Where(s => s.IsExecution == true)
                         .Any(),

                     // آخر حالة قضية
                     currentCaseStatusDto = x.CaseStages.Where(s => s.CaseStageStatus == CaseStageStatus.Inprogress && s.LkCaseStatus != null)
                                                        .OrderByDescending(s => s.Index)
                                                        .Select(a => new CurrentCaseStatusDto
                                                        {
                                                            CurrentCaseStatusId = a.LkCaseStatusId,
                                                            CaseStatusEn = a.LkCaseStatus.NameEn,
                                                            CaseStatusAr = a.LkCaseStatus.NameAr,
                                                        })
                                                        .FirstOrDefault(),
                     // Case Direction   جهة القضية
                     caseDirectionDto = x.LKCourtType != null && x.LKCourtType.LKCaseDirection != null ? new CaseDirectionDto
                     {
                         CaseDirectionId = x.LKCourtType.LKCaseDirectionId,
                         CaseDirectionEn = x.LKCourtType.LKCaseDirection.NameEn,
                         CaseDirectionAr = x.LKCourtType.LKCaseDirection.NameAr,
                     }
                                                                                                       : null,

                     // Court Type   نوع المحكمة
                     courtTypeDto = x.LKCourtType != null ? new CourtTypeDto
                     {
                         CourtTypeId = x.LKCourtTypeId,
                         CourtTypeEn = x.LKCourtType.NameEn,
                         CourtTypeAr = x.LKCourtType.NameAr,
                     } : null,
                     // Lawsuit Type  نوع الدعوي
                     lawsuitTypeDto = new LawsuitTypeDto
                     {
                         LawsuitTypeId = x.LKLawsuitTypeId,
                         LawsuitTypeEn = x.LKLawsuitType.NameEn,
                         LawsuitTypeAr = x.LKLawsuitType.NameAr,
                     },
                     // Team Members
                     TeamMembers = x.CaseTeamMembers.Select(tm => new CaseTeamMemberDto
                     {
                         Id = tm.Id,
                         UserId = tm.UserId,
                         Index = tm.Index,
                         TeamMemberType = tm.TeamMemberType,
                         MemberWeight = tm.MemberWeight,
                         IsActive = tm.IsActive,
                         CaseMemberProgress = tm.CaseMemberProgress,
                     }).ToList(),

                     // Case Persons
                     CasePerson = x.CasePersons.Select(cp => new AllCasePersonDto
                     {
                         Id = cp.Id,
                         CasePersonType = cp.CasePersonType,
                         Name = cp.Litigant != null ? cp.Litigant.Name : null,
                         IdentityNumber = cp.Litigant != null ? cp.Litigant.IdentityNumber : null,
                         PhoneNumber = cp.Litigant != null ? cp.Litigant.PhoneNumber : null
                     }).ToList(),


                     // ارجع is delation in case stage
                     isdelation = x.CaseStages.All(a => a.IsDeletion == true),

                     // نتيجة القضية
                     caseResult = x.CaseStages.SelectMany(stage => stage.CaseStageSessions)
                                                  .SelectMany(session => session.SessionReport)
                                                  .OrderByDescending(report => report.CreatedOn)
                                                  .Select(report => report.CaseResult).FirstOrDefault(),


                     appelData = x.CaseStages.Where(a => a.LKPleadingStage != null && a.LKPleadingStage.pleadingData == PleadingData.Appeal)
                        .OrderBy(a => a.CreatedOn)
                        .Select(st => new AppelData()
                        {
                            AppealDate = st.CreatedOn,
                            AppealNumber = st.CaseNumber,

                        }).FirstOrDefault(),
                     //  الابتدائية
                     elementarydata = x.CaseStages
                        .Where(a => a.LKPleadingStage != null && a.LKPleadingStage.pleadingData == PleadingData.Elementary)
                        .OrderBy(a => a.CreatedOn)
                        .Select(st => new Elementarydata()
                        {
                            ElementaryDate = st.CreatedOn,
                            ElementaryNumber = st.CaseNumber,

                        }).FirstOrDefault(),
                     //  الاعتراض
                     highdata = x.CaseStages
                        .Where(a => a.LKPleadingStage != null && a.LKPleadingStage.pleadingData == PleadingData.High)
                        .OrderBy(a => a.CreatedOn)
                        .Select(st => new Highdata()
                        {
                            HighDate = st.CreatedOn,
                            HighNumber = st.CaseNumber,

                        }).FirstOrDefault(),
                     CaseDate = x.CreatedOn,

                     // المدة النظامية
                     Regularperiod = x.FromRegulatoryDuration.HasValue && x.ToRegulatoryDuration.HasValue ? x.ToRegulatoryDuration.Value - x.FromRegulatoryDuration.Value : null,
                     FromRegulatoryDuration = x.FromRegulatoryDuration,
                     ToRegulatoryDuration = x.ToRegulatoryDuration,
                     sessionAndTime = x.CaseStages.Where(a => a.State != State.Deleted)
                                                  .SelectMany(a => a.CaseStageSessions)
                                                  .Where(s => s.State != State.Deleted && s.SessionDate > DateTime.Now && s.sessionStatus != SessionStatus.Finished)

                                                  .OrderByDescending(a => a.SessionDate)
                                                  .Select(a => new SessionAndTime
                                                  {
                                                      SessionDate = a.SessionDate,
                                                      SessionTime = a.SessionTime,
                                                  }).FirstOrDefault(),
                     // Categories
                     CaseCategories = x.CaseCategories.Select(cc => new AllCaseCategoryDto
                     {
                         CaseCategoryId = cc.CategoryId,
                     }).ToList(),
                     JudgmentDate = x.CaseStages
                            .Where(s => s.CaseStageSessions
                                .Any(a => a.SessionReport
                                    .Any(r => r.SessionResult == SessionResult.Judgment)))
                            .OrderByDescending(s => s.CreatedOn)
                            .Select(s => (DateTime?)s.CreatedOn)
                            .FirstOrDefault(),
                     CaseByIdRegulatoryDurations = x.RegulatoryDuration != null ? new CaseByIdRegulatoryDurationDto
                     {
                         NameAr = x.RegulatoryDuration.NameAr,
                         NameEn = x.RegulatoryDuration.NameEn,
                         NumberOfDays = x.RegulatoryDuration.NumberOfDays,
                         regulatoryDurationType = x.RegulatoryDuration.regulatoryDurationType,
                     } : new CaseByIdRegulatoryDurationDto(),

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
                    return Result<GetAllArchiveCasesResponse>.Success(new GetAllArchiveCasesResponse(), _sharedLocalizer["RetrievedSuccessfully"]);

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

                var usersDict = allUserData?.UserData?.Where(u => !string.IsNullOrEmpty(u.UserId)).GroupBy(u => u.UserId.ToLower()).ToDictionary(g => g.Key, g => g.First());

                var categoryIds = cases
                    .SelectMany(x => x.CaseCategories.Select(tm => tm.CaseCategoryId))
                    .Where(id => id != null)
                    .Select(id => id.ToString())
                    .ToList();
                var allcategoryData = await _studyCategoryClient.GetCategoriesByIds(categoryIds);

                var categpriesDict = allcategoryData?.Where(u => !string.IsNullOrEmpty(u.Id)).GroupBy(u => u.Id.ToLower()).ToDictionary(g => g.Key, g => g.First());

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

                var response = new GetAllArchiveCasesResponse
                {
                    AllCases = cases,
                    PageIndex = _ResponsePagination.PageIndex,
                    PageSize = _ResponsePagination.PageSize,
                    TotalItems = _ResponsePagination.TotalItems,
                    TotalPages = _ResponsePagination.TotalPages,
                };

                return Result<GetAllArchiveCasesResponse>.Success(
                    response, _sharedLocalizer["RetrievedSuccessfully"]);
            }
            catch (Exception ex)
            {
                return Result<GetAllArchiveCasesResponse>.Error(_sharedLocalizer[$"ErrorWhileRetrievingData{ex.Message}"]);
            }
        }
    }
}
