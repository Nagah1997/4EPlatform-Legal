using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.IClientGrpc.Transaction;
using _4EPlatform.Application.Proto;
using _4EPlatform_studies_Aggregator.Protos.StudyCategories;
using Google.Protobuf.Collections;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById
{
    public class GetCaseByIdHandler : IRequestHandler<GetCaseByIdQuery, Result<GetCaseByIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        public Guid _loggedInUserId;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly IUserClient _userClient;
        private readonly StudyCategoryProtoSevice.StudyCategoryProtoSeviceClient _studyCategoryProto;
        private readonly OpeningKeysProtoServies.OpeningKeysProtoServiesClient _openingKeysProto;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly ITransactionClient transactionClient;

        public GetCaseByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor _httpContextAccessor, LookUpsService.LookUpsServiceClient lookUpsServiceProto, IUserClient userClient, StudyCategoryProtoSevice.StudyCategoryProtoSeviceClient studyCategoryProto, OpeningKeysProtoServies.OpeningKeysProtoServiesClient openingKeysProto, ILoginUserValidation loginUserValidation, ITransactionClient transactionClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _lookUpsServiceProto = lookUpsServiceProto;
            _userClient = userClient;
            _studyCategoryProto = studyCategoryProto;
            _openingKeysProto = openingKeysProto;
            _loginUserValidation = loginUserValidation;
            this.transactionClient = transactionClient;
        }

        public async Task<Result<GetCaseByIdResponse>> Handle(GetCaseByIdQuery request, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Retrieves detailed information about a specific case by its Id.
            /// The response includes case basic data, secret level information,
            /// related case numbers, lawsuit details, persons involved in the case,
            /// case categories with their hierarchical structure, opening keys,
            /// and counts of related entities such as cases, studies, transactions, and tasks.
            /// 
            /// The endpoint also validates whether the logged-in user is authorized
            /// to view the case based on case membership or secret level permissions.
            /// </summary>
            /// <returns>
            /// Returns the case details wrapped in <see cref="Result{GetCaseByIdResponse}"/>.
            /// </returns>
            /// <exception cref="UnauthorizedAccessException">
            /// Thrown when the logged-in user is not allowed to access the case.
            /// </exception>
            /// <exception cref="ArgumentNullException">
            /// Thrown when the requested case does not exist.
            /// </exception>

            try
            {


                var caseById = _unitOfWork.Repository<Case>().GetAllAsTracking(
                             x => x.State != State.Deleted && x.Id == request.Id).Include(x => x.CaseCategories).FirstOrDefault();

                if (caseById == null)
                {
                    return Result<GetCaseByIdResponse>.Error(
                        _sharedLocalizer["NotFound"]);
                }
                var secertLevelList = await _lookUpsServiceProto.GetAllSecretLevelAsync(new RequestedLookUpAll { });
                var caseSecertLevelData = secertLevelList.LookUpData.Where(x => x.Id == caseById.LKSecertLevelId.ToString()).FirstOrDefault();

                var caseMembers = caseById.CaseTeamMembers?
                    .Select(i => i.UserId)
                    .ToList() ?? new List<Guid?>();

                if (!caseMembers.Contains(_loggedInUserId))
                {
                    await _loginUserValidation.CheckLoginUserSecretLevel(null, caseById.LKSecertLevelId, caseById.Id);
                }

                var userCaseStatus = new UserCaseStatus();

                if (caseById.IsFinished == true && caseById.CaseStatus == CaseStatus.Archived)
                {
                    userCaseStatus = UserCaseStatus.Archived;
                }
                else if (caseById.CaseTeamMembers?.Any(x => x.UserId == _loggedInUserId) == true)
                {
                    //if (caseById.CaseNewsPapers.Any(x => x.CaseTeamMember?.UserId == _loggedInUserId && x.CaseTeamMember.CaseMemberProgress == CaseMemberProgress.InProgress))
                    //    (caseById.CaseNewsPapers.Any(x => x.CaseTeamMember?.UserId == _loggedInUserId) ||
                    if (caseById.CaseTeamMembers.Any(x => x?.UserId == _loggedInUserId && x.CaseMemberProgress == CaseMemberProgress.InProgress))
                    {
                        userCaseStatus = UserCaseStatus.Incoming;
                    }
                    else
                    {
                        userCaseStatus = UserCaseStatus.InProgress;
                    }
                }
                else
                {
                    userCaseStatus = UserCaseStatus.NotMember;
                }


                #region StudyCategoriesData
                var requestCategory = new RequestGetStudyCategoriesByIdsProto();
                var categoryIds = caseById.CaseCategories.Select(x => x.CategoryId.ToString()).ToList() ?? new List<string>();
                requestCategory.Ids.AddRange(categoryIds);
                var category = _studyCategoryProto.GetCategoriesById(requestCategory);
                #endregion

                #region StudyOpeningKeys
                var openingKeysRequest = new RequestGetOpeningKeysDataByIdsProto();

                openingKeysRequest.Ids.AddRange(
                    caseById.CaseOpeningKeys.Select(x => x.OpeningKeyId.ToString()));
                #endregion

                var openingKeys = _openingKeysProto.GetOpeningKeysDataByIds(openingKeysRequest);
                var attachmentTypes = await _lookUpsServiceProto.GetListLkAttachmentTypeAsync(new RequestedLookUpList { }, cancellationToken: cancellationToken);
                var sessionDateAndTime = caseById.CaseStages?
                    .Where(x => x.State != State.Deleted)
                    .SelectMany(x => x.CaseStageSessions)
                    .Where(x => x.State != State.Deleted && x.SessionDate > DateTime.Now && x.sessionStatus != SessionStatus.Finished)
                    .OrderByDescending(x => x.SessionDate)
                    .Select(x => new
                    {
                        SessionDate = (DateTime?)x.SessionDate,
                        SessionTim = x.SessionTime
                    })
                    .FirstOrDefault();
                var currentStage = caseById.CaseStages?
                        .Where(s => s.CaseStageStatus == CaseStageStatus.Inprogress)
                        .FirstOrDefault();
                var allCaseStatus = caseById.CaseNewsPapers.Where(x => x.State != State.Deleted && x.SourceType == SourceType.BOG && x.CaseNewsPaperType == CaseNewsPaperType.NewPaper && x.CaseTeamMember != null && x.IsFinished == false).Select(x => x.CaseStatus).ToList();
                allCaseStatus.Add(caseById.CaseStatus);
                var allStatus = allCaseStatus.Distinct().ToList();
                //  var caseStage = caseById?.CaseStages?.OrderByDescending(x => x.CreatedOn)?.FirstOrDefault(x => x.State != State.Deleted);
                var lkCaseStatuse = currentStage?.LkCaseStatus;

                var CurentUsrRoles = await _unitOfWork.Repository<CaseTeamMember>()
                                                      .GetAllAsTracking(x => x.CaseId == caseById.Id)
                                                      .ToListAsync(cancellationToken);
                var currentUserRoles = CurentUsrRoles?.Where(x => x.UserId == _loggedInUserId).ToList();
                var selectedTeamMember = currentUserRoles?.Count > 1 ?
                                         currentUserRoles.FirstOrDefault(x => x.CaseMemberProgress == CaseMemberProgress.InProgress) ??
                                         currentUserRoles.FirstOrDefault() :
                                         currentUserRoles?.FirstOrDefault();


                var InprogressTeamMember = CurentUsrRoles.FirstOrDefault(x => x.CaseMemberProgress == CaseMemberProgress.InProgress &&
                                                                              x.IsActive == true &&
                                                                              x.teamMemberChangeType == TeamMemberChangeType.Main &&
                                                                              x.IsRepresntor == false)?.TeamMemberType;

                var dto = new GetCaseByIdDto
                {
                    FromRegulatoryDuration = caseById.FromRegulatoryDuration,
                    ToRegulatoryDuration = caseById.ToRegulatoryDuration,
                    UserCaseStatus = userCaseStatus,
                    CaseName = caseById.CaseName,
                    Attribution = caseById.Attribution,
                    SummaryOfTheLawsuit = caseById.SummaryOfTheLawsuit,

                    CurrentTeamMemberType = selectedTeamMember?.TeamMemberType,
                    InprogressTeamMemberType = CurentUsrRoles.FirstOrDefault(x => x.CaseMemberProgress == CaseMemberProgress.InProgress && x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main)?.TeamMemberType,
                    IsRepresntor = selectedTeamMember?.IsRepresntor,
                    TeamMemberChangeType = selectedTeamMember?.teamMemberChangeType,

                    CaseStatus = caseById.CaseStatus,
                    ExecutionStatus = caseById.ExecutionStatus,
                    LKSecertLevelId = caseById.LKSecertLevelId,
                    SecretLevelNameAr = caseSecertLevelData?.NameAr,
                    SecretLevelNameEn = caseSecertLevelData?.NameEn,
                    PleadingStatus = caseById.PleadingStatus,
                    Code = caseById.Code,
                    AllStatus = allStatus,
                    CreatedOn = caseById.CreatedOn,
                    CurrentPleadingStageId = currentStage?.LKPleadingStageId,
                    CurrentPleadingStageEn = currentStage?.LKPleadingStage?.NameEn,
                    CurrentPleadingStageAr = currentStage?.LKPleadingStage?.NameAr,
                    SessionDate = sessionDateAndTime?.SessionDate,
                    SessionTime = sessionDateAndTime?.SessionTim,
                    IsClaimed = caseById.IsClaimed,
                    Judgment = caseById.Judgment ?? "",
                    LawsuitDate = caseById.LawsuitDate,
                    LawsuitDescription = caseById.LawsuitDescription,
                    LKCourtTypeId = caseById.LKCourtTypeId,
                    LKCourtTypeNameAr = caseById.LKCourtType?.NameAr,
                    LKCourtTypeNameEn = caseById.LKCourtType?.NameEn,
                    CaseDirectionNameAr = caseById.LKCourtType?.LKCaseDirection?.NameAr,
                    CaseDirectionNameEn = caseById.LKCourtType?.LKCaseDirection?.NameEn,
                    LKLawsuitTypeId = caseById.LKLawsuitTypeId,
                    LKLawsuitTypeNameAr = caseById.LKLawsuitType?.NameAr,
                    LKLawsuitTypeNameEn = caseById.LKLawsuitType?.NameEn,
                    TracsactionNumber = caseById.TracsactionNumber,
                    TransactionId = caseById.TransactionId,
                    Weight = caseById.Weight,
                    CaseResult = currentStage?.CaseStageSessions.OrderByDescending(x => x.CreatedOn).FirstOrDefault(x => x.State != State.Deleted)?.SessionReport?.FirstOrDefault()?.CaseResult,
                    RelatedCasesCount = caseById.CaseRelations?.Count(x => x.CaseRelationReference == CaseRelationReference.Case) ?? 0,
                    RelatedStudiesCount = caseById.CaseRelations?.Count(x => x.CaseRelationReference == CaseRelationReference.Study) ?? 0,
                    RelatedTransactionsCount = caseById.CaseRelations?.Count(x => x.CaseRelationReference == CaseRelationReference.Transaction) ?? 0,
                    RelatedTasksCount = caseById.CaseRelations?.Count(x => x.CaseRelationReference == CaseRelationReference.Task) ?? 0,
                    LawsuitRequests = caseById.LawsuitRequests.Select(x => new LawsuitRequestData
                    {
                        LawsuitRequest = x.Description,
                        LawsuitId = x.Id
                    }).ToList() ?? null,
                    CaseNumbers = caseById.CaseStages?
                         .OrderBy(x => x.CreatedOn)
                         .Select(x => new CaseNumbersDto
                         {
                             CaseNumber = x.CaseNumber,
                             PleadingData = x.LKPleadingStage?.pleadingData,
                             Index = x.Index,
                             CaseStageStatus = x.CaseStageStatus
                         }).ToList() ?? new List<CaseNumbersDto>(),
                    LKCaseStatus = new GetCaseByIdLKCaseStatusDto
                    {
                        NameAr = lkCaseStatuse?.NameAr,
                        NameEn = lkCaseStatuse?.NameAr,
                        ExecutionStatus = lkCaseStatuse?.ExecutionStatus,
                        PleadingStatus = lkCaseStatuse?.PleadingStatus,
                        IsHaveSession = lkCaseStatuse?.IsHaveSession,
                        LkCaseStatusType = lkCaseStatuse?.LkCaseStatusType
                    } ?? new GetCaseByIdLKCaseStatusDto(),
                    PleadingStage = new CaseByIdPleadingStageDto
                    {
                        NameAr = currentStage?.LKPleadingStage?.NameAr,
                        NameEn = currentStage?.LKPleadingStage?.NameEn,
                        pleadingData = currentStage?.LKPleadingStage?.pleadingData,
                        pleadingType = currentStage?.LKPleadingStage?.pleadingType,
                        IsExecution = currentStage?.IsExecution
                    } ?? new CaseByIdPleadingStageDto(),
                    CaseByIdCompleteData = caseById?.CaseReferrals?
                             .Where(x => x != null && x.State != State.Deleted)
                             .Select(x => new CaseByIdCompleteDataDto
                             {
                                 Note = x.Note,
                                 CompleteAttachments = x.CaseNewsPaper?.CaseNewsPaperAttachments?
                                     .Where(a => a.State != State.Deleted && a.AttachmentAction == AttachmentAction.Complete)
                                     .Select(a => new CompleteAttachmentDto
                                     {
                                         LkSecretLevelId = a.LkSecretLevelId,
                                         Description = a.Description,
                                         LkSecretLevelNameAr = secertLevelList?.LookUpData?
                                             .Where(s => s.Id == a.LkSecretLevelId.ToString())
                                             .Select(s => s.NameAr)
                                             .FirstOrDefault(),
                                         LkSecretLevelNameEn = secertLevelList?.LookUpData?
                                             .Where(s => s.Id == a.LkSecretLevelId.ToString())
                                             .Select(s => s.NameEn)
                                             .FirstOrDefault(),
                                         FileName = a.FileName,
                                         AttachmentAction = a.AttachmentAction,
                                         CaseNewsPaperCommentId = a.CaseNewsPaperCommentId,
                                         FileUrl = a.FileUrl,
                                         LkAttachmentTypeId = a.LkAttachmentTypeId,
                                         LkAttachmentTypelNameEn = attachmentTypes?.LookUpData?
                                             .Where(t => t.Id == a.LkAttachmentTypeId.ToString())
                                             .Select(t => t.NameEn)
                                             .FirstOrDefault(),
                                         LkAttachmentTypeNameAr = attachmentTypes?.LookUpData?
                                             .Where(t => t.Id == a.LkAttachmentTypeId.ToString())
                                             .Select(t => t.NameAr)
                                             .FirstOrDefault(),
                                         Name = a.Name,
                                         Note = a.Note
                                     }).ToList() ?? new List<CompleteAttachmentDto>()
                             }).ToList() ?? new List<CaseByIdCompleteDataDto>(),

                    CaseByIdRegulatoryDurations = new CaseByIdRegulatoryDurationDto
                    {
                        NameAr = caseById.RegulatoryDuration?.NameAr,
                        NameEn = caseById.RegulatoryDuration?.NameEn,
                        NumberOfDays = caseById.RegulatoryDuration?.NumberOfDays,
                        regulatoryDurationType = caseById.RegulatoryDuration?.regulatoryDurationType,
                    } ?? new CaseByIdRegulatoryDurationDto(),
                    CasePersons = caseById.CasePersons?
                         .Where(x => x.Litigant != null)
                         .Select(x => new CasePersonDto
                         {
                             CasePersonType = x.CasePersonType,
                             Name = x.Litigant!.Name,
                             IdentityNumber = x.Litigant.IdentityNumber,
                             LKIdentityTypeId = x.Litigant.LKIdentityTypeId,
                             PhoneNumber = x.Litigant.PhoneNumber,
                             Template = x.Litigant.Template,
                         }).ToList() ?? new List<CasePersonDto>(),
                    CaseCategories = (categoryIds ?? new List<string>())
                         .Select(id => FindFullCategoryTree(category?.StudyCategories ?? new RepeatedField<StudyCategoriesDataProto>(), id))
                         .Where(tree => tree != null)
                         .GroupBy(tree => tree!.Id)
                         .Select(g => g.First()!)
                         .ToList(),
                    CaseOpeningKeys = openingKeys?.OpeningKeysFileData?
                         .Select(ok => new CaseByIdOpeningKeyDto
                         {
                             Id = Guid.TryParse(ok.Id, out var pId) ? pId : default,
                             OpeningKeyFileName = ok.Name,
                             OpeningKeys = ok.OpeningKeys
                                 .Where(k => k.Id != null && (caseById.CaseOpeningKeys?.Select(x => x.OpeningKeyId.ToString()).Contains(k.Id) ?? false))
                                 .Select(k => new OpeningKeys
                                 {
                                     Id = Guid.TryParse(k.Id, out var cId) ? cId : default,
                                     Name = k.Name,
                                     ClassificationsType = k.ClassificationsType.Select(ct => (ClassificationsType)ct).Distinct().ToList()
                                 }).ToList()
                         })
                         .Where(ok => ok.OpeningKeys.Any())
                         .ToList() ?? new List<CaseByIdOpeningKeyDto>()
                };

                if (dto.TransactionId != null)
                {
                    var TransactionData = await transactionClient.GetTransactionData(dto.TransactionId.ToString().ToLower());
                    dto.LK_SubjectNatureId = TransactionData.LKSubjectNatureId;
                    dto.LK_SubjectNatureCode = TransactionData.LKSubjectNatureCode;
                    dto.LK_SubjectNatureEn = TransactionData.LKSubjectNatureEn;
                    dto.LK_SubjectNatureAr = TransactionData.LKSubjectNatureAr;
                }
                return Result<GetCaseByIdResponse>.Success(new GetCaseByIdResponse
                {
                    Dto = dto
                });
            }
            catch (Exception ex)
            {
                return Result<GetCaseByIdResponse>.Error(
                    _sharedLocalizer["ErrorOccurred"] + ": " + ex.Message);
            }
        }



        #region ReturnStudyCategoriesTree
        private bool FindPath(StudyCategoriesDataProto node, string targetId, List<StudyCategoriesDataProto> path)
        {
            if (node == null) return false;

            path.Add(node);

            if (node.Id != null && node.Id.Equals(targetId, StringComparison.OrdinalIgnoreCase))
                return true;

            foreach (var child in node.StudyCategory)
            {
                if (FindPath(child, targetId, path))
                    return true;
            }

            path.RemoveAt(path.Count - 1);
            return false;
        }

        private CaseByIdCategoryDto BuildTreeFromPath(List<StudyCategoriesDataProto> path)
        {
            CaseByIdCategoryDto? root = null;
            CaseByIdCategoryDto? current = null;

            foreach (var level in path)
            {
                var dto = new CaseByIdCategoryDto
                {
                    Id = Guid.TryParse(level.Id, out Guid id) ? id : null,
                    NameAr = level.NameAr,
                    NameEn = level.NameEn,
                    ClassificationsType = level.ClassificationsTypes.Select(ct => (ClassificationsType)ct).Distinct().ToList(),
                    StudyCategories = new List<CaseByIdCategoryDto>()
                };

                if (root == null) root = dto;
                else current!.StudyCategories.Add(dto);

                current = dto;
            }

            return root!;
        }
        private CaseByIdCategoryDto? FindFullCategoryTree(IEnumerable<StudyCategoriesDataProto> roots, string targetId)
        {
            foreach (var root in roots)
            {
                var path = new List<StudyCategoriesDataProto>();
                if (FindPath(root, targetId, path))
                    return BuildTreeFromPath(path);
            }
            return null;
        }

        #endregion
    }


}

