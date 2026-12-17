using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using _4EPlatform.Application.Features.ImplementationFeatures.Query.ParentClass;
using _4EPlatform.Application.Helpers;
using _4EPlatform.Application.LookupsProto.Protos;
using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatForm.Infrastrucure.Pagination;
using _4EPlatform_studies_Aggregator.Protos.Users;
using ControlPanel.UserManagement.Protos;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.ImplementationFeatures.Query.GetAllArchiveImplementation
{
    public class GetAllArchiveImplementationHandler(IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        IHttpContextAccessor _httpContextAccessor, UserProtoService.UserProtoServiceClient _userProto,
        UserRoleTypeService.UserRoleTypeServiceClient _userRole,
        LookUpsService.LookUpsServiceClient _lookUpsServiceProto) : IRequestHandler<GetAllArchiveImplementationQuery, Result<GetAllArchiveImplementationResponse>>
    {
        private readonly Guid _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        private ResponsePagination _ResponsePagination = new ResponsePagination();
        /// <summary>
        /// Retrieves a paginated list of archived implementation cases assigned to the logged-in user, filtered by the provided criteria.
        /// </summary>
        public async Task<Result<GetAllArchiveImplementationResponse>> Handle(GetAllArchiveImplementationQuery request, CancellationToken cancellationToken)
        {

            var SecretRequest = new RequestUsersById();
            SecretRequest.UserId.Add(_loggedInUser.ToString());
            var lkSerctids = _userRole.GetUserSecretLevelByIds(SecretRequest);

            var SecretIds = new ResponseGetListLKSecretUpToLoggin();

            if (lkSerctids.UserSecretLevels.Any())
            {
                SecretIds = _lookUpsServiceProto.GetListLKSecretUpToLoggin(new RequestGetListLKSecretUpToLoggin { LKSecretId = lkSerctids.UserSecretLevels.FirstOrDefault().SecretLevels });

            }


            var filter = FilterImplementation.BuildImplementationFilter(request.Request)
                        .WithArchiveFilters(request.Request);

            filter = filter.And(x =>
                x.CaseStages.Any(x => x.CaseStageStatus == CaseStageStatus.Inprogress && x.IsExecution) &&
                x.CaseStatus == CaseStatus.Archived &&
                (x.LKSecertLevelId == null || SecretIds.LKSecretIds.Where(s => s != null).Contains(x.LKSecertLevelId.ToString()))
            );

            var cases = _unitOfWork.Repository<Case>()
                .GetAllAsNoTracking(filter, request.Request.PageNumber, request.Request.PageSize, ref _ResponsePagination)
                .ToList()
                .Select(x =>
                {
                    var currentOwner = x.CaseTeamMembers
                        .Where(m => m.CaseMemberProgress == CaseMemberProgress.InProgress && m.IsActive).ToList();

                    var currentStage = x.CaseStages
                        .Where(s => s.CaseStageStatus == CaseStageStatus.Inprogress)
                        .OrderByDescending(s => s.Index)
                        .FirstOrDefault();
                    var Status = x.CaseNewsPapers.Where(x => !x.IsFinished && x.CaseTeamMemberId != null && x.SourceType == SourceType.BOG).Select(x => x.CaseStatus).ToList();
                    Status.Add(x.CaseStatus);
                    Status.Distinct();

                    return new GetAllArchiveLitigationDto
                    {
                        Id = x.Id,
                        Code = x.Code,
                        Judgment = x.Judgment,
                        IsClaimed = x.IsClaimed,
                        CaseStatus = Status,
                        PleadingStatus = x.PleadingStatus,
                        ExecutionStatus = x.ExecutionStatus,
                        LawsuitDate = x.LawsuitDate,

                        CurrentOwners = currentOwner.Select(co => new CurrentLitigationOwners
                        {
                            CurrentOwnerId = co.UserId,
                            CurrentOwnerType = (int?)co?.TeamMemberType
                        }).ToList(),

                        //// المسؤول الحالي
                        //CurrentOwnerId = currentOwner?.UserId,
                        //CurrentOwnerType = (int?)currentOwner?.TeamMemberType ?? -1,

                        // آخر مرحلة ترافع
                        CurrentPleadingStageId = currentStage?.LKPleadingStageId,
                        CurrentPleadingStageEn = currentStage?.LKPleadingStage?.NameEn,
                        CurrentPleadingStageAr = currentStage?.LKPleadingStage?.NameAr,

                        // آخر حالة قضية
                        CurrentCaseStatusId = currentStage?.LkCaseStatusId,
                        CaseStatusEn = currentStage?.LkCaseStatus?.NameEn,
                        CaseStatusAr = currentStage?.LkCaseStatus?.NameAr,

                        // جهة القضية
                        CaseDirectionId = x.LKCourtType?.LKCaseDirectionId,
                        CaseDirectionEn = x.LKCourtType?.LKCaseDirection?.NameEn,
                        CaseDirectionAr = x.LKCourtType?.LKCaseDirection?.NameAr,



                        // نوع الدعوي
                        LawsuitTypeId = x.LKLawsuitTypeId,
                        LawsuitTypeEn = x.LKLawsuitType?.NameEn,
                        LawsuitTypeAr = x.LKLawsuitType?.NameAr,

                        // فريق العمل
                        TeamMembers = x.CaseTeamMembers.Select(tm => new LitigationTeamMemberDto
                        {
                            Id = tm.Id,
                            UserId = tm.UserId,
                            Index = tm.Index,
                            TeamMemberType = tm.TeamMemberType,
                            MemberWeight = tm.MemberWeight,
                            IsActive = tm.IsActive,
                            CaseMemberProgress = tm.CaseMemberProgress,
                        }).ToList(),

                        // مدعي و مدعي عليه
                        CasePerson = x.CasePersons.Select(cp => new AllLitigationPersonDto
                        {
                            Id = cp.Id,
                            CasePersonType = cp.CasePersonType,
                            Name = cp.Litigant?.Name,
                            IdentityNumber = cp.Litigant?.IdentityNumber,
                            PhoneNumber = cp.Litigant?.PhoneNumber
                        }).ToList(),
                    };
                })
                .ToList();

            if (!cases.Any())
                return Result<GetAllArchiveImplementationResponse>.Success(new GetAllArchiveImplementationResponse(), _sharedLocalizer["RetrievedSuccessfully"]);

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

            var allUserData = _userProto.GetListOfUsers(userIds);

            var usersDict = allUserData?.UserData?
                .Where(u => !string.IsNullOrEmpty(u.UserId))
                .ToDictionary(u => u.UserId.ToLower(), u => u);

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
            }

            // ================= RESPONSE =================

            var response = new GetAllArchiveImplementationResponse
            {
                AllCases = cases,
                PageIndex = _ResponsePagination.PageIndex,
                PageSize = _ResponsePagination.PageSize,
                TotalItems = _ResponsePagination.TotalItems,
                TotalPages = _ResponsePagination.TotalPages,
            };

            return Result<GetAllArchiveImplementationResponse>.Success(
                response, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
