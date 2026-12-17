using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos;
using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using _4EPlatform.Application.IClientGrpc.Category;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetLawsuitFileByCaseId
{
    public class GetLawsuitFileByCaseIdHandler(IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        LookUpsService.LookUpsServiceClient _lookUpsServiceProto,
        IStudyCategoryClient _studyCategoryClient,
        IHttpContextAccessor _httpContextAccessor, UserProtoService.UserProtoServiceClient _userProto) : 
        IRequestHandler<GetLawsuitFileByCaseIdQuery, Result<GetLawsuitFileByCaseIdResponse>>
    {
        //private readonly Guid _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        //private ResponsePagination _ResponsePagination = new ResponsePagination();

        /// <summary>
        /// Retrieves the full lawsuit file for a case, including case stages, sessions, session reports,
        /// newspapers, team members, attachments, and judgment files, enriched with lookup data.
        /// </summary>
        public async Task<Result<GetLawsuitFileByCaseIdResponse>> Handle(
            GetLawsuitFileByCaseIdQuery request,
            CancellationToken cancellationToken)
        {
            // ============================================================
            // 1) القضية الأساسية + بيانات المحكمة + جهة القضية + نوع الدعوى + المدة النظامية
            // ============================================================
            var caseData = await _unitOfWork.Repository<Case>()
                .GetAllAsNoTracking(c => c.Id == request.CaseId)
                .Select(c => new
                {
                    c.Id,
                    c.CaseName,
                    c.Code,
                    c.TracsactionNumber,
                    c.Weight,
                    c.SummaryOfTheLawsuit,
                    c.LawsuitDescription,
                    c.Judgment,
                    c.LawsuitDate,
                    c.CaseStatus,
                    c.PleadingStatus,
                    c.ExecutionStatus,
                    c.FromRegulatoryDuration,
                    c.ToRegulatoryDuration,
                    c.LKSecertLevelId,
                    c.CreatedOn,

                    RegulatoryDurationName = c.RegulatoryDuration != null ? c.RegulatoryDuration.NameAr : null,

                    LawsuitTypeName = c.LKLawsuitType != null ? c.LKLawsuitType.NameAr : null,
                    LawsuitTypeNameEn = c.LKLawsuitType != null ? c.LKLawsuitType.NameEn : null,

                    CourtTypeId = c.LKCourtType != null ? c.LKCourtType.Id : (Guid?)null,
                    CourtTypeNameAr = c.LKCourtType != null ? c.LKCourtType.NameAr : null,
                    CourtTypeNameEn = c.LKCourtType != null ? c.LKCourtType.NameEn : null,

                    CaseDirectionId = c.LKCourtType != null && c.LKCourtType.LKCaseDirection != null
                                        ? c.LKCourtType.LKCaseDirection.Id : (Guid?)null,
                    CaseDirectionNameAr = c.LKCourtType != null && c.LKCourtType.LKCaseDirection != null
                                        ? c.LKCourtType.LKCaseDirection.NameAr : null,
                    CaseDirectionNameEn = c.LKCourtType != null && c.LKCourtType.LKCaseDirection != null
                                        ? c.LKCourtType.LKCaseDirection.NameEn : null,
                    Attachments= c.AttachmentCases.Select(a => new AttachmentDto
                    {
                        Id = a.Id,
                        FileName = a.FileName,
                        Name = a.Name,
                        FileUrl = a.FileUrl,
                        Description = a.Description,
                        Note = a.Note,
                        IsAttachmentMain = a.IsAttachmentMain,
                    }).ToList(),
                    LawsuitRequests = c.LawsuitRequests.Select(lr => new LawsuitRequestData
                    {
                        LawsuitId = lr.Id,
                        LawsuitRequest = lr.Description
                    }).ToList(),
                    CaseGeneralNotes = c.CaseGeneralNotes.Select(gn => gn.Note).ToList(),


                    appelData = c.CaseStages.Select(stage => stage.LKPleadingStage)
                                                .Where(pleading => pleading.pleadingData == PleadingData.Appeal)
                                                .Select(a => new AppelData() { AppealDate = a.CreatedOn, AppealNumber = a.Id.ToString() }
                                                 ).FirstOrDefault(),
                    //  الاستئناف
                    elementarydata = c.CaseStages.Select(stage => stage.LKPleadingStage)
                                                .Where(pleading => pleading.pleadingData == PleadingData.Elementary)
                                                .Select(a => new Elementarydata() { ElementaryDate = a.CreatedOn, ElementaryNumber = a.Id.ToString() }
                                                 ).FirstOrDefault(),
                    //  الاعتراض
                    highdata = c.CaseStages.Select(stage => stage.LKPleadingStage)
                                                .Where(pleading => pleading.pleadingData == PleadingData.High)
                                                .Select(a => new Highdata() { HighDate = a.CreatedOn, HighNumber = a.Id.ToString() }
                                                 ).FirstOrDefault(),
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (caseData == null)
                return Result<GetLawsuitFileByCaseIdResponse>.Success(new GetLawsuitFileByCaseIdResponse(), "Case not found");

            // ============================================================
            // 2) تحديد المرحلة المطلوبة (InProgress أولاً، وإلا آخر مرحلة)
            //    على مستوى الداتابيز مباشرة
            // ============================================================
            var stageData = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(cs => cs.CaseId == request.CaseId && !cs.IsDeletion)
                .OrderByDescending(cs => cs.CaseStageStatus == CaseStageStatus.Inprogress) // InProgress الأول
                .ThenByDescending(cs => cs.CreatedOn)                                     // الأحدث
                .Select(cs => new
                {
                    cs.Id,
                    cs.CaseNumber,
                    //cs.CaseStageStatus,
                    //cs.JudgmentNumber,
                    //cs.FinishedDate,
                    //cs.JudgeName,
                    //cs.IsExecution,
                    //cs.CreatedOn,

                    PleadingStageId = cs.LKPleadingStage != null ? cs.LKPleadingStage.Id : (Guid?)null,
                    PleadingStageNameAr = cs.LKPleadingStage != null ? cs.LKPleadingStage.NameAr : null,
                    PleadingStageNameEn = cs.LKPleadingStage != null ? cs.LKPleadingStage.NameEn : null,

                    LkCaseStatusId = cs.LkCaseStatus != null ? cs.LkCaseStatus.Id : (Guid?)null,
                    LkCaseStatusNameAr = cs.LkCaseStatus != null ? cs.LkCaseStatus.NameAr : null,
                    LkCaseStatusNameEn = cs.LkCaseStatus != null ? cs.LkCaseStatus.NameEn : null,
                    LkCaseStatusType = cs.LkCaseStatus != null ? cs.LkCaseStatus.LkCaseStatusType : null,
                    CourtAreaId = cs.CourtArea != null ? cs.CourtArea.Id : (Guid?)null,
                    CourtAreaNameAr = cs.CourtArea != null ? cs.CourtArea.NameAr : null,
                    CourtAreaNameEn = cs.CourtArea != null ? cs.CourtArea.NameEn : null,

                    RegulatoryDurationName = cs.RegulatoryDuration != null ? cs.RegulatoryDuration.NameAr : null,

                    nextSessionTime = cs.CaseStageSessions
                                                .Where(s => s.State != State.Deleted && s.sessionStatus != SessionStatus.Finished && s.SessionDate > DateTime.Now)
                                              .OrderByDescending(a => a.SessionDate)
                                              .Select(a => new SessionAndTime
                                              {
                                                  SessionDate = a.SessionDate,
                                                  SessionTime = a.SessionTime,
                                              }).FirstOrDefault()

                })
                .FirstOrDefaultAsync(cancellationToken);



            var secertLevelList = await _lookUpsServiceProto.GetAllSecretLevelAsync(new RequestedLookUpAll { });
            var caseSecertLevelData = secertLevelList.LookUpData.Where(x => x.Id == caseData.LKSecertLevelId.ToString()).FirstOrDefault();
            // ============================================================
            // 8) بناء الـ Response
            // ============================================================
            var response = new GetLawsuitFileByCaseIdDto
            {
                CaseId = caseData.Id,
                CaseName = caseData?.CaseName,
                Code = caseData.Code,
                TracsactionNumber = caseData.TracsactionNumber,
                Weight = caseData.Weight,
                SummaryOfTheLawsuit = caseData.SummaryOfTheLawsuit,
                LawsuitDescription = caseData.LawsuitDescription,
                Judgment = caseData.Judgment,
                LawsuitDate = caseData.LawsuitDate,
                CaseStatus = caseData.CaseStatus,
                PleadingStatus = caseData.PleadingStatus,
                ExecutionStatus = caseData.ExecutionStatus,
                FromRegulatoryDuration = caseData.FromRegulatoryDuration,
                ToRegulatoryDuration = caseData.ToRegulatoryDuration,
                RegulatoryDurationName = caseData.RegulatoryDurationName,
                CreationDate = caseData.CreatedOn,
                LawsuitTypeName = caseData.LawsuitTypeName,
                LawsuitTypeNameEn = caseData.LawsuitTypeNameEn,
                LKSecertLevelId = caseData.LKSecertLevelId,
                SecretLevelNameAr = caseSecertLevelData?.NameAr,
                SecretLevelNameEn = caseSecertLevelData?.NameEn,
                NextSessionTime = stageData?.nextSessionTime,

                courtTypeDto = caseData.CourtTypeId != null ? new CourtTypeDto
                {
                    CourtTypeId = caseData.CourtTypeId.Value,
                    CourtTypeAr = caseData.CourtTypeNameAr,
                    CourtTypeEn = caseData.CourtTypeNameEn
                } : null,

                caseDirectionDto = caseData.CaseDirectionId != null ? new CaseDirectionDto
                {
                    CaseDirectionId = caseData.CaseDirectionId.Value,
                    CaseDirectionAr = caseData.CaseDirectionNameAr,
                    CaseDirectionEn = caseData.CaseDirectionNameEn
                } : null,

                Attachments = caseData.Attachments,
                LawsuitRequests = caseData.LawsuitRequests,
                CaseGeneralNotes = caseData.CaseGeneralNotes,
                //caseRelations = caseRelations,
                currentPleadingStageDto= new CurrentPleadingStageDto
                {

                    CurrentPleadingStageAr = stageData?.PleadingStageNameAr,
                    CurrentPleadingStageEn = stageData?.PleadingStageNameEn,
                    CurrentPleadingStageId = stageData?.PleadingStageId

                },
                LKCaseStatus = stageData?.LkCaseStatusId != null ? new GetCaseByIdLKCaseStatusDto
                {
                    NameAr = stageData.LkCaseStatusNameAr,
                    NameEn = stageData.LkCaseStatusNameEn,
                    LkCaseStatusType = stageData.LkCaseStatusType
                } : null
            };


            return Result<GetLawsuitFileByCaseIdResponse>.Success(new GetLawsuitFileByCaseIdResponse
            {
                LawsuitFile = response
            });
        }
    }
}
