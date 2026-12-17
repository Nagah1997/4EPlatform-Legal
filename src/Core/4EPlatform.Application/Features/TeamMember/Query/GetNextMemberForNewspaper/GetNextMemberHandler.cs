using _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain;
using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.TeamMember.Query.GetNextMemberForNewspaper
{
    /// <summary>
    /// Handler for resolving the next eligible team member in workflow order for a given newspaper.
    /// </summary>
    public class GetNextMemberHandler : IRequestHandler<GetNextMemberQuery, Result<GetNextMemberResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        public Guid _loggedInUserId;
        private readonly IUserClient _userClient;
        private readonly ILoginUserValidation _loginUserValidation;

        public GetNextMemberHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IHttpContextAccessor httpContextAccessor,
            IUserClient userClient,
            ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _userClient = userClient;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _loginUserValidation = loginUserValidation;
        }

        public async Task<Result<GetNextMemberResponse>> Handle(GetNextMemberQuery request, CancellationToken cancellationToken)
        {

            // ── 1. Load the CaseNewsPaper ────────────────────────────────────────────
            var newspaper = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(x => x.Id == request.requestdto.NewsPaperId)
                .Select(a=> new
                {
                    a.Id,
                    a.CaseId,
                    CaseStageIsExecution = a.CaseStage != null && a.CaseStage.IsExecution,
                    CaseTeamMemberId=a.CaseTeamMemberId
                })
                .FirstOrDefaultAsync(cancellationToken);
            //var newspaper = await _unitOfWork.Repository<CaseNewsPaper>()
            //    .GetAllAsNoTracking(x => x.Id == request.requestdto.NewsPaperId)
            //    .Include(x => x.Case)
            //    .Include(x => x.CaseStage)
            //    .FirstOrDefaultAsync(cancellationToken);

            if (newspaper == null)
                return Result<GetNextMemberResponse>.Error(_sharedLocalizer["NotFoundCaseNewsPaper"]);

            var caseId = newspaper.CaseId.GetValueOrDefault();
            var teamMembers = await _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsNoTracking(x => x.CaseId == caseId && x.IsActive && x.teamMemberChangeType == TeamMemberChangeType.Main)
                .ToListAsync(cancellationToken);

            // ── 2. Identify the Logged-in User's Role ───────────────────────────────
            var currentMember = teamMembers.FirstOrDefault(x => x.UserId == _loggedInUserId&&x.CaseMemberProgress== CaseMemberProgress.InProgress&&x.Id==newspaper.CaseTeamMemberId);
            if (currentMember == null)
            {
                // In case the user is not in the team but has permission or is from technical office
                // But generally, only team members handle newspaper passing.
                return Result<GetNextMemberResponse>.Error(_sharedLocalizer["YouAreNotAuthorizedToPerformThisAction"]);
            }

            var nextMembersList = new List<CaseTeamMember>();
          
            bool isReturned = _unitOfWork.Repository<History>()
                .GetAllAsNoTracking(a => a.CaseNewsPaperId == newspaper.Id && a.Action == HistoryAction.Returned)
                .Any();
            //bool isExecution = newspaper.CaseStage?.IsExecution ?? false;
            bool isExecution = newspaper.CaseStageIsExecution;
            if (isReturned)
            {
                ReturnedNewspaper(teamMembers, currentMember, nextMembersList,isExecution);
            }
            else
            {
                NotReturnedNewspaper(teamMembers, currentMember, nextMembersList, isExecution);
            }

            // ── 3. Map to DTO ──────────────────────────────────────────────────────
            if (!nextMembersList.Any())
            {
                return Result<GetNextMemberResponse>.Success(new GetNextMemberResponse { NextMembers = new List<GetTeamMemberByCaseIdDto>() });
            }

            var nextUserIds = nextMembersList.Select(x => x.UserId.GetValueOrDefault().ToString()).ToList();
            var usersData = await _userClient.GetUsersByIds(nextUserIds);
            var usersDataDic= usersData.ToDictionary(x =>
            {
                Guid.TryParse(x.UserId, out Guid userId);
                return userId;

            }, x => x); // For quick lookup  
            var responseDto = nextMembersList.OrderBy(a=>a.Index).Select(x => new GetTeamMemberByCaseIdDto
            {
                Id = x.Id,
                UserId = x.UserId,
                UserName = GetUserFullName(x.UserId, usersDataDic),
                ExternalUserName = x.ExternalUserName,
                MemberWeight = x.MemberWeight,
                TeamMemberType = x.TeamMemberType,
                CaseMemberProgress = x.CaseMemberProgress,
                IsRepresntor = x.IsRepresntor,
                CaseId = x.CaseId,
                IsActive = x.IsActive,
                teamMemberChangeType = x.teamMemberChangeType,
                Index = x.Index
            }).ToList();

            return Result<GetNextMemberResponse>.Success(
                new GetNextMemberResponse { NextMembers = responseDto },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
        private  void ReturnedNewspaper(List<CaseTeamMember> teamMembers, CaseTeamMember currentMember, List<CaseTeamMember> nextMembersList, bool isExecution)
        {
            // ── Scenario: Newspaper Returned ─────────────────────────────────────
            if (currentMember.TeamMemberType == TeamMemberType.LegalStudy)
            {
                // Return all Participants and Accreditors
                nextMembersList.AddRange(teamMembers.Where(x =>(x.TeamMemberType == TeamMemberType.Legalparticipant || x.TeamMemberType == TeamMemberType.LegalCertified)
                                                                && FilterByExecution(x,isExecution)));
            }
            else if (currentMember.TeamMemberType == TeamMemberType.Legalparticipant)
            {
                // Return all higher-index Participants and all Accreditors
                nextMembersList.AddRange(teamMembers.Where(x => 
                ((x.TeamMemberType == TeamMemberType.Legalparticipant && x.Index > currentMember.Index) || x.TeamMemberType == TeamMemberType.LegalCertified)
                && FilterByExecution(x, isExecution)));
            }
            else if (currentMember.TeamMemberType == TeamMemberType.LegalCertified)
            {
                // Return all Representatives
                nextMembersList.AddRange(teamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalRepresntor&& FilterByExecution(x, isExecution)));
            }
        }

        private void NotReturnedNewspaper(List<CaseTeamMember> teamMembers, CaseTeamMember currentMember, List<CaseTeamMember> nextMembersList, bool isExecution)
        {
            // ── Scenario: Not Returned ───────────────────────────────────────────
            // Find single next member in path sequence
            if (currentMember.TeamMemberType == TeamMemberType.LegalStudy)
            {
                // Next is the first participant (by index)
                var nextParticipant = teamMembers
                    .Where(x => x.TeamMemberType == TeamMemberType.Legalparticipant && FilterByExecution(x, isExecution))
                    .OrderBy(x => x.Index)
                    .FirstOrDefault();

                if (nextParticipant != null)
                {
                    nextMembersList.Add(nextParticipant);
                }
                else
                {
                    // If no participant, go to Accreditor
                    var nextAccreditor = teamMembers
                        .Where(x => x.TeamMemberType == TeamMemberType.LegalCertified && FilterByExecution(x, isExecution))
                        .FirstOrDefault();
                    if (nextAccreditor != null) nextMembersList.Add(nextAccreditor);
                }
            }
            else if (currentMember.TeamMemberType == TeamMemberType.Legalparticipant)
            {
                // Next participant by index
                var nextParticipant = teamMembers
                    .Where(x => x.TeamMemberType == TeamMemberType.Legalparticipant && x.Index > currentMember.Index && FilterByExecution(x, isExecution))
                    .OrderBy(x => x.Index)
                    .FirstOrDefault();

                if (nextParticipant != null)
                {
                    nextMembersList.Add(nextParticipant);
                }
                else
                {
                    // Go to Accreditor
                    var nextAccreditor = teamMembers
                        .Where(x => x.TeamMemberType == TeamMemberType.LegalCertified && FilterByExecution(x, isExecution))
                        .FirstOrDefault();
                    if (nextAccreditor != null) nextMembersList.Add(nextAccreditor);
                }
            }
            else if (currentMember.TeamMemberType == TeamMemberType.LegalCertified)
            {
                // Go to Representative
                var nextRepresentative = teamMembers
                    .Where(x => x.TeamMemberType == TeamMemberType.LegalRepresntor && FilterByExecution(x, isExecution))
                    .FirstOrDefault();

                if (nextRepresentative != null) nextMembersList.Add(nextRepresentative);
            }
        }


        private bool FilterByExecution(CaseTeamMember member, bool isExecution)
        {
            if (isExecution)
            {
                return  member.StageTeamMemberType!=StageTeamMemberType.Pleading;
            }
            else
            {
                return member.StageTeamMemberType != StageTeamMemberType.Execution;
            }
        }

        private string GetUserFullName(Guid? userId, Dictionary<Guid,ResponseGetUserById> responseGetUserByIds)
        {
            if (userId == null || responseGetUserByIds == null) return null;

            responseGetUserByIds.TryGetValue(userId.GetValueOrDefault(), out ResponseGetUserById userData);
           
            return userData != null ? $"{userData.FirstName} {userData.SecondName} {userData.ThirdName} {userData.FourthName}" : null;
        }


    }
}
