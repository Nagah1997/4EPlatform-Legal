using _4EPlatform.Application.Helpers.LoginUserValidation;
using ControlPanel.ORGHierararchy.Protos;
using System.Text.Json;

namespace _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetById
{
    public class GetCaseNewsPaperHistoryByIdHandler : IRequestHandler<GetCaseNewsPaperHistoryByIdQuery, Result<GetCaseNewsPaperHistoryByIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        public Guid _loggedInUserId;
        private ResponsePagination _responseDTO;
        private readonly UserProtoService.UserProtoServiceClient _userProto;
        private readonly OrgMembersProtoService.OrgMembersProtoServiceClient _orgMembersProtoService;
        private readonly ILoginUserValidation _loginUserValidation;


        public GetCaseNewsPaperHistoryByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor _httpContextAccessor, UserProtoService.UserProtoServiceClient userProto, OrgMembersProtoService.OrgMembersProtoServiceClient orgMembersProtoService, ILoginUserValidation loginUserValidation)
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
        /// Handles the retrieval of history records for a specified CaseNewsPaperId, applying pagination and enriching
        /// each record with user and organization information. Returns a result containing the mapped history records
        /// as DTOs.Summary:
        /// </summary>
        /// <remarks>This method enriches the history records with user and organization details, and
        /// checks user permissions based on the CaseNewsPaper's security level. If the logged-in user does not have the
        /// required permissions, the method returns Unauthorized.</remarks>
        /// <param name="request">The query object containing the CaseNewsPaperId, page number, and page size used to filter and paginate the
        /// history records.</param>
        /// <param name="cancellationToken">A token that can be used to cancel the asynchronous operation.</param>
        /// <returns>A result containing a list of history records mapped to DTOs. Returns NotFound if no history records exist;


        public async Task<Result<GetCaseNewsPaperHistoryByIdResponse>> Handle(GetCaseNewsPaperHistoryByIdQuery request, CancellationToken cancellationToken)
        {

            var allHistory = new List<GetCaseNewsPaperHistoryByIdDto>();




            var histories = _unitOfWork.Repository<History>().GetAllAsNoTracking(e => e.CaseNewsPaperId == request.Request.CaseNewsPaperId,
                                request.Request.PageNumber,
                                request.Request.PageSize,
                                ref _responseDTO, e=>e.CreatedOn ).ToList();

            if (!histories.Any())
                return Result<GetCaseNewsPaperHistoryByIdResponse>
                    .Success(new GetCaseNewsPaperHistoryByIdResponse() { DTO = new List<GetCaseNewsPaperHistoryByIdDto>() }, _sharedLocalizer["RetrievedSuccessfully"]);





            var userIds = new RequestedUserList();
            var useridss = histories.Select(x => x.CreatedBy).ToList();
            userIds.UserId.AddRange(useridss.Select(x => x.ToString()));
            var allUserData = _userProto.GetListOfUsers(userIds);

            var allUsersDictionoary = allUserData?.UserData?.ToDictionary(user => user.UserId.ToLower(), user => user) ?? new Dictionary<string, ResponseGetUserById>();

            var orgMembers = new RequestGetOrgForMembers();
            orgMembers.UserId.AddRange(useridss.Select(x => x.ToString()));
            var orgMembersResponse = _orgMembersProtoService.GetOrgForMembers(orgMembers);

            var teamMembers = histories.FirstOrDefault()?.CaseNewsPaper.Case?.CaseTeamMembers;
            var caseMembers = teamMembers?.Select(i => i.UserId).Where(id => id.HasValue).ToList() ?? new List<Guid?>();

            if (!caseMembers.Contains(_loggedInUserId))
            {
                await _loginUserValidation.CheckLoginUserSecretLevel(null, histories.FirstOrDefault()?.CaseNewsPaper.Case?.LKSecertLevelId, histories.FirstOrDefault()?.CaseNewsPaper.Case?.Id);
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

                var history = new GetCaseNewsPaperHistoryByIdDto
                {
                    Id = item.Id.ToString(),
                    Action = (item.Action == HistoryAction.UnderApproval
                           || item.Action == HistoryAction.UnderReview)
                           ? HistoryAction.Returned
                           : item.Action,
                    CreatedOn = item.CreatedOn,
                    CreatedBy = allUsersDictionoary.TryGetValue(item.CreatedBy.ToString().ToLower(), out var createdByUser) ?
                                                    $"{createdByUser.FirstName} {createdByUser.SecondName} {createdByUser.ThirdName} {createdByUser.FourthName}": "",
                    CreatedByImgUrl = allUserData?.UserData?.FirstOrDefault(user =>
                                   user.UserId.ToLower() == item.CreatedBy.ToString().ToLower())?.ImgUrl ?? "",
                    //CreatedByRoles = allUserData?.UserData?.FirstOrDefault(user =>
                    //         user.UserId.ToLower() == item.CreatedBy.ToString().ToLower())?.Roles.ToString() ?? "",
                     CreatedByRoles = teamMembers?.FirstOrDefault(x => x.UserId.ToString()?.ToLower() == item.CreatedBy.ToString().ToLower())?.TeamMemberType?.ToString() ?? "",
                     CreatedTeamMemberType = teamMembers?.FirstOrDefault(x => x.UserId.ToString()?.ToLower() == item.CreatedBy.ToString().ToLower())?.TeamMemberType,

                    OrgNameAr = orgMembersResponse?.ResponseALLManger?.FirstOrDefault(org =>
                                                       org.MebmerId.ToLower() == item.CreatedBy.ToString().ToLower())?.OrgNameAr ?? "",
                    OrgNameEn = orgMembersResponse?.ResponseALLManger?.FirstOrDefault(org =>
                                                         org.MebmerId.ToLower() == item.CreatedBy.ToString().ToLower())?.OrgNameEn ?? "",
                    NewValue = item.NewValue ?? "",
                    OldValue = item.OldValue ?? "",
                    TableName = item.TableName ?? "",
                    Note = item.Note ?? "",
                    NewValueParsed = !string.IsNullOrWhiteSpace(item.NewValue)
                    ? JsonSerializer.Deserialize<Dictionary<string, object>>(item.NewValue)
                    : null,
                    OldValueParsed = !string.IsNullOrWhiteSpace(item.OldValue)
                    ? JsonSerializer.Deserialize<Dictionary<string, object>>(item.OldValue)
                    : null,
                    IsFromAi=item.IsFromAi,
                    Feedbacks = feedbacks.TryGetValue(item.Id, out var itemFeedbacks) ? itemFeedbacks : new()

                };

                allHistory.Add(history);

            }





            if (!allHistory.Any() || allHistory.Count() == 0)
            {
                return Result<GetCaseNewsPaperHistoryByIdResponse>.Success(new GetCaseNewsPaperHistoryByIdResponse() { DTO = new List<GetCaseNewsPaperHistoryByIdDto>() }, _sharedLocalizer["RetrievedSuccessfully"]);
            }





            return Result<GetCaseNewsPaperHistoryByIdResponse>.Success(new GetCaseNewsPaperHistoryByIdResponse() { DTO = allHistory }, _sharedLocalizer["RetrievedSuccessfully"]);

        }
    }
}
