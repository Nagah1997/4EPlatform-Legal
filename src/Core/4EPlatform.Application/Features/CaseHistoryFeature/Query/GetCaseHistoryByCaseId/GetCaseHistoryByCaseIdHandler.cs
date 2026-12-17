using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatForm.Infrastrucure.Pagination;
using ControlPanel.ORGHierararchy.Protos;
using System.Text.Json;
namespace _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetCaseHistoryByCaseId
{
    public class GetCaseHistoryByCaseIdHandler : IRequestHandler<GetCaseHistoryByCaseIdQuery, Result<GetCaseHistoryByCaseIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        public Guid _loggedInUserId;
        private ResponsePagination _responseDTO;
        private readonly UserProtoService.UserProtoServiceClient _userProto;
        private readonly OrgMembersProtoService.OrgMembersProtoServiceClient _orgMembersProtoService;
        private readonly ILoginUserValidation _loginUserValidation;


        public GetCaseHistoryByCaseIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor _httpContextAccessor, UserProtoService.UserProtoServiceClient userProto, OrgMembersProtoService.OrgMembersProtoServiceClient orgMembersProtoService, ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _responseDTO = new ResponsePagination();
            _userProto = userProto;
            _orgMembersProtoService = orgMembersProtoService;
            _loginUserValidation = loginUserValidation;
        }

        /// <summary>
        /// Retrieves the full activity history log for a specific legal case, including status changes, team member transitions, and action timestamps.
        /// </summary>
        public async Task<Result<GetCaseHistoryByCaseIdResponse>> Handle(GetCaseHistoryByCaseIdQuery request, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Retrieves the audit/history records for a specific case by CaseId.
            /// The response returns a paginated list of history entries that represent actual changes
            /// (entries where <c>NewValue</c> differs from <c>OldValue</c>), with optional filtering by:
            /// date range, history action, case stage, legal tables filters, and creator username.
            /// 
            /// The endpoint enriches each history record with the creator user name and organization info,
            /// and parses <c>NewValue</c>/<c>OldValue</c> JSON into key/value dictionaries when available.
            /// 
            /// The endpoint also validates whether the logged-in user is authorized to view the case history
            /// based on case membership or secret level permissions.
            /// </summary>
            /// <returns>
            /// Returns case history details wrapped in <see cref="Result{GetCaseHistoryByCaseIdResponse}"/>.
            /// </returns>
            /// <exception cref="UnauthorizedAccessException">
            /// Thrown when the logged-in user is not allowed to access the case history.
            /// </exception>
            /// <exception cref="ArgumentNullException">
            /// Thrown when required request filters (e.g., legal tables filters) are missing or invalid.
            /// </exception>
            /// <exception cref="Exception">
            /// Thrown when an unexpected error occurs while retrieving or parsing case history data.
            /// </exception>
            /// 
            var allHistory = new List<GetCaseHistoryByCaseIdDto>();

            if (request.Request.LegalTablesFilter == null && request.Request.LegalTablesFilter?.Count == 0)
                return Result<GetCaseHistoryByCaseIdResponse>.
                        Success(new GetCaseHistoryByCaseIdResponse() { GetCaseHistoryByCaseIdDtos = allHistory }, _sharedLocalizer["RetrievedSuccessfully"]);
            try
            {

                DateTime? fromDate = request.Request.FromDate?.Date;
                DateTime? toDate = request.Request.EndDate?.Date;

                bool includeAll = request.Request.LegalTablesFilter == null || request.Request.LegalTablesFilter
                    .Contains(LegalTablesFilter.All);

                var allowedFilterNames = request.Request.LegalTablesFilter?
                    .Select(f => Enum.GetName(typeof(LegalTablesFilter), f))
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .ToHashSet(StringComparer.OrdinalIgnoreCase) ?? new HashSet<string?>() ;

                var histories = _unitOfWork.Repository<History>()
                                .GetAllAsTracking(
                                    e =>
                                        e.CaseId == request.Request.CaseId &&
                                        (!fromDate.HasValue || e.CreatedOn.Date >= fromDate.Value) &&
                                        (!toDate.HasValue || e.CreatedOn.Date <= toDate.Value) &&
                                        (request.Request.HistoryAction == null|| !request.Request.HistoryAction.Any() || 
                                          (e.Action!=null&&request.Request.HistoryAction.Contains(e.Action.Value))) &&
                                        (request.Request.CaseStageId == null || e.CaseStageId == request.Request.CaseStageId) &&
                                        (request.Request.isFromAI == null || e.IsFromAi == request.Request.isFromAI) &&
                                        (includeAll || allowedFilterNames.Contains(e.TableName)),
                                    request.Request.PageNumber,
                                    request.Request.PageSize,
                                    ref _responseDTO
                                )
                                .Where(h => h.NewValue != h.OldValue)
                                .ToList().OrderByDescending(x => x.CreatedOn);

                if (!histories.Any())
                {
                    Console.WriteLine("----------------------------------------------------------------");
                    Console.WriteLine("----------------------------------------------------------------");

                    return Result<GetCaseHistoryByCaseIdResponse>.
                       Success(new GetCaseHistoryByCaseIdResponse() { GetCaseHistoryByCaseIdDtos = allHistory }, _sharedLocalizer["RetrievedSuccessfully"]);
                }


                var caseData = histories.FirstOrDefault()?.Case;
                var userIds = new RequestedUserList();
                var useridss = histories.Select(x => x.CreatedBy).ToList();
                useridss.AddRange(
                histories
                    .Where(x => x.ToTeamMember?.UserId != null)
                    .Select(x => x.ToTeamMember!.UserId!.Value));
                userIds.UserId.AddRange(useridss.Select(x => x.ToString()));
                var allUserData = _userProto.GetListOfUsers(userIds);

                var orgMembers = new RequestGetOrgForMembers();
                orgMembers.UserId.AddRange(useridss.Select(x => x.ToString()));
                var orgMembersResponse = _orgMembersProtoService.GetOrgForMembers(orgMembers);

                var caseMembers = histories.FirstOrDefault()?.Case?.CaseTeamMembers.Select(i => i.UserId).ToList();

                if (!caseMembers.Contains(_loggedInUserId))
                {
                    await _loginUserValidation.CheckLoginUserSecretLevel(null, histories.FirstOrDefault()?.Case?.LKSecertLevelId, request.Request.CaseId);
                }

                var aiHistoryIds = histories.Where(h => h.IsFromAi).Select(h => h.Id).ToList();
                var feedbacks = _unitOfWork.Repository<CaseHistoryFeedback>()
                    .GetAllAsNoTracking(f => aiHistoryIds.Contains(f.HistoryId))
                    .OrderBy(f => f.CreatedOn)
                    .ToList()
                    .GroupBy(f => f.HistoryId)
                    .ToDictionary(g => g.Key, g => g.Select(HistoryFeedbackDto.From).ToList());


                foreach (var item in histories)
                {
                    var toUser = allUserData?.UserData?
                   .FirstOrDefault(user =>
                       string.Equals(user.UserId, item.ToTeamMember?.UserId.ToString(), StringComparison.OrdinalIgnoreCase));

                    var fromUser = allUserData?.UserData?
                        .FirstOrDefault(user =>
                            string.Equals(user.UserId, item.CreatedBy.ToString(), StringComparison.OrdinalIgnoreCase));
                    var history =
                        new GetCaseHistoryByCaseIdDto
                        {

                            Id = item.Id.ToString(),
                            Action = item.Action,
                            CreatedOn = item.CreatedOn,
                            CreatedBy = allUserData?.UserData?.FirstOrDefault(user =>
                                           user.UserId.ToLower() == item.CreatedBy.ToString().ToLower())?.UserName ?? "",
                            OrgNameAr = orgMembersResponse?.ResponseALLManger?.FirstOrDefault(org =>
                                                               org.MebmerId.ToLower() == item.CreatedBy.ToString().ToLower())?.OrgNameAr ?? "",
                            OrgNameEn = orgMembersResponse?.ResponseALLManger?.FirstOrDefault(org =>
                                                                 org.MebmerId.ToLower() == item.CreatedBy.ToString().ToLower())?.OrgNameEn ?? "",

                            ToUserName = toUser != null
                                    ? $"{toUser.FirstName} {toUser.SecondName} {toUser.ThirdName} {toUser.FourthName}".Trim()
                                    : "",

                            ToUserImage = toUser?.ImgUrl ?? "",

                            FromUserName = fromUser != null
                                        ? $"{fromUser.FirstName} {fromUser.SecondName} {fromUser.ThirdName} {fromUser.FourthName}".Trim()
                                        : "",

                            FromUserImage = fromUser?.ImgUrl ?? "",
                            NewValue = item.NewValue ?? "",
                            OldValue = item.OldValue ?? "",
                            TableName = item.TableName ?? "",
                            FromUserType = caseData?.CaseTeamMembers?.Where(T => T.UserId == item.CreatedBy)?.FirstOrDefault()?.TeamMemberType,
                            ToUserId = item.ToTeamMember?.UserId.ToString() ?? "",
                            ToTeamMemberType = item.ToTeamMember?.TeamMemberType,
                            CaseNumber = caseData?.CaseStages?.FirstOrDefault(cs => cs.Id == item.CaseStageId)?.CaseNumber ?? "",
                            Note = item.Note ?? null,
                            RecordId = item.RecordId.ToString() ?? null,
                            NewValueParsed = !string.IsNullOrWhiteSpace(item.NewValue)
                            ? JsonSerializer.Deserialize<Dictionary<string, object>>(item.NewValue)
                            : null,
                            OldValueParsed = !string.IsNullOrWhiteSpace(item.OldValue)
                            ? JsonSerializer.Deserialize<Dictionary<string, object>>(item.OldValue)
                            : null,
                            IsFromAi=item.IsFromAi,
                            Feedbacks = feedbacks.TryGetValue(item.Id, out var itemFeedbacks) ? itemFeedbacks : new(),

                        };
                    if (history.NewValue != history.OldValue)
                    {
                        allHistory.Add(history);
                    }
                }




                if (!string.IsNullOrEmpty(request.Request.UserName))
                    allHistory = allHistory.Where(e => (e.CreatedBy ?? "").ToLower().Contains((request.Request.UserName ?? "").ToLower())).ToList();

                if (!allHistory.Any() || allHistory.Count() == 0)
                {
                    Console.WriteLine("----------------------------------------------------------------");
                    Console.WriteLine("----------------------------------------------------------------");
                    return Result<GetCaseHistoryByCaseIdResponse>.Success(new GetCaseHistoryByCaseIdResponse() { GetCaseHistoryByCaseIdDtos = allHistory }, _sharedLocalizer["RetrievedSuccessfully"]);
                }


            }
            catch (Exception ex)
            {
                return Result<GetCaseHistoryByCaseIdResponse>.Error(ex.Message);
            }

            return Result<GetCaseHistoryByCaseIdResponse>.Success(new GetCaseHistoryByCaseIdResponse()
            { GetCaseHistoryByCaseIdDtos = allHistory ,

                PageIndex = _responseDTO.PageIndex,
                PageSize = _responseDTO.PageSize,
                TotalPages = _responseDTO.TotalPages,

            }, _sharedLocalizer["RetrievedSuccessfully"]);

        }
    }
}
