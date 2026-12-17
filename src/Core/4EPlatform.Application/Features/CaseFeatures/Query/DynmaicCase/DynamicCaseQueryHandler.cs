namespace _4EPlatform.Application.Features.CaseFeatures.Query.DynmaicCase
{
    public class DynamicCaseQueryHandler : IRequestHandler<DynamicCaseQuery, Result<DynamicCaseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        private readonly IUserClient _userClient;

        public DynamicCaseQueryHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IUserClient userClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _userClient = userClient;
        }

        /// <summary>
        /// Retrieves dynamic case data fields (case number, lawsuit/appeal/objection dates,
        /// judgment info, last stage, and current team member data) for a given case and optional stage filter.
        /// </summary>
        public async Task<Result<DynamicCaseDto>> Handle(DynamicCaseQuery request, CancellationToken cancellationToken)
        {

            var caseDto = await _unitOfWork.Repository<Case>()
                   .GetAllAsNoTracking(a => a.Id == request.CaseId)
                   .Select(x => new DynamicCaseDto
                   {
                       CaseNumber = x.CaseStages.Where(a => request.CaseStageId == null || a.Id == request.CaseStageId)
                               .OrderByDescending(x => x.CreatedOn)
                               .Select(x => x.CaseNumber)
                               .FirstOrDefault(),

                       AppealNumber = x.CaseStages.Where(a => request.CaseStageId == null || a.Id == request.CaseStageId).Select(stage => stage.LKPleadingStage)
                                                      .Where(pleading => pleading.pleadingData == PleadingData.Appeal)
                                                      .Select(a => a.Id.ToString()).FirstOrDefault(),

                       ObjectionNumber = x.CaseStages.Where(a => request.CaseStageId == null || a.Id == request.CaseStageId).Select(stage => stage.LKPleadingStage)
                                                      .Where(pleading => pleading.pleadingData == PleadingData.High)
                                                      .Select(a => a.Id.ToString()).FirstOrDefault(),

                       LawsuitDate = x.LawsuitDate,

                       AppealDate = x.CaseStages.Where(a => request.CaseStageId == null || a.Id == request.CaseStageId).Select(stage => stage.LKPleadingStage)
                                                      .Where(pleading => pleading.pleadingData == PleadingData.Appeal)
                                                      .Select(a => a.CreatedOn).FirstOrDefault(),


                       ObjectionDate = x.CaseStages.Where(a => request.CaseStageId == null || a.Id == request.CaseStageId).Select(stage => stage.LKPleadingStage)
                                                      .Where(pleading => pleading.pleadingData == PleadingData.High)
                                                      .Select(a => a.CreatedOn).FirstOrDefault(),

                       pleadingData = x.CaseStages.Where(a => request.CaseStageId == null || a.Id == request.CaseStageId).OrderByDescending(a => a.CreatedOn)
                                                    .Select(a => a.LKPleadingStage.pleadingData).FirstOrDefault(),

                       ApprovalDate = x.CaseStages.Where(a => request.CaseStageId == null || a.Id == request.CaseStageId)
                           .Where(s => s.CaseStageSessions
                               .Any(a => a.SessionReport
                                   .Any(r => r.SessionResult == SessionResult.Judgment)))
                           .OrderByDescending(s => s.CreatedOn)
                           .Select(s => (DateTime?)s.CreatedOn)
                           .FirstOrDefault(),
                       JudgeName = x.CaseStages.Where(a => request.CaseStageId == null || a.Id == request.CaseStageId)
                           .Where(s => s.CaseStageSessions
                               .Any(a => a.SessionReport
                                   .Any(r => r.SessionResult == SessionResult.Judgment)))
                           .OrderByDescending(s => s.CreatedOn)
                           .Select(s => s.JudgeName)
                           .FirstOrDefault(),


                       CasePerson = x.CasePersons.Select(cp => new PersonDto
                       {
                           Id = cp.Id,
                           CasePersonType = cp.CasePersonType,
                           Name = cp.Litigant.Name,
                           IdentityNumber = cp.Litigant.IdentityNumber,
                           PhoneNumber = cp.Litigant.PhoneNumber
                       }).ToList(),


                       TeamMembers = x.CaseTeamMembers.Select(tm => new TeamMemberDto
                       {
                           Id = tm.Id,
                           UserId = tm.UserId,
                           Index = tm.Index,
                           TeamMemberType = tm.TeamMemberType,
                           MemberWeight = tm.MemberWeight,
                           IsActive = tm.IsActive,
                           CaseMemberProgress = tm.CaseMemberProgress,
                       }).ToList(),


                       IssuingCircuit = x.CaseStages
                   .Where(a => a.Id == request.CaseStageId)
                   .Select(stage => stage.CourtArea)
                   .Select(a => new CourtAreaDto
                   {
                       NameAr = a.NameAr,
                       NameEn = a.NameEn
                   }).FirstOrDefault(),


                       CurrentCourtPresident = x.CaseStages
                   .Where(a => a.Id == request.CaseStageId)
                   .Select(a => a.JudgeName).FirstOrDefault(),


                       JudgmentText = x.Judgment,
                       CurrentCourt = new CourtAreaDto
                       {
                           NameAr = x.LKCourtType.NameAr,
                           NameEn = x.LKCourtType.NameEn,
                       },

                       AdditionalFile = x.CaseNewsPapers.Where(n => n.Id == request.casenewspaperID).SelectMany(n => n.CaseNewsPaperDepartments).SelectMany(d => d.CaseNewsPaperFields).Where(f => f.FieldsType == FieldsType.File).Select(f => f.FieldValue).ToList()
                   }).FirstOrDefaultAsync() ?? new DynamicCaseDto();

            var UsersIds = caseDto.TeamMembers.Select(a => a.UserId.ToString().ToLower()).ToList();

            var userdate = await _userClient.GetUsersByIds(UsersIds);

            var userDict = userdate.ToDictionary(u => u.UserId.ToString().ToLower(), u => u);

            foreach (var teamMember in caseDto.TeamMembers)
            {
                if (teamMember.UserId.HasValue && userDict.TryGetValue(teamMember.UserId.Value.ToString().ToLower(), out var user))
                {
                    teamMember.UserName = user.FirstName + " " + user.SecondName + " " + user.ThirdName + " " + user.FourthName;
                }
            }


            return Result<DynamicCaseDto>.Success(caseDto, _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }
}
