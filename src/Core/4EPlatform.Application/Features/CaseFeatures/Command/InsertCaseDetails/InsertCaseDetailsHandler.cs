using _4EPlatform.Domain.Models.LookUps;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.InsertCaseDetails
{
    public class InsertCaseDetailsHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer,
        IWebHostEnvironment _webHostEnvironment, IHttpContextAccessor _httpContextAccessor, ILookupClient _lookupClient,
        INotificationClient _notificationClient) :
        IRequestHandler<InsertCaseDetailsCommand, Result<InsertCaseDetailsResponse>>
    {
        /// <summary>
        /// Handles inserting a new case by mapping and saving case basic data,
        /// generating a unique case code, assigning categories and opening keys,
        /// uploading and linking case attachments,
        /// and creating the initial case stage based on the selected pleading stage.
        /// </summary>
        /// <returns>
        /// Returns the created CaseId when the operation succeeds.
        /// </returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<Result<InsertCaseDetailsResponse>> Handle(InsertCaseDetailsCommand request, CancellationToken cancellationToken)
        {
            #region check login user is LegalSecretary
            var _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

            var legalSecretary =await _lookupClient.GetDefaultUser(DefaultUserType.Legal, TeamMemberType.LegalSecretary);

            if (_loggedInUser != legalSecretary)
            {
                return Result<InsertCaseDetailsResponse>.Error(_sharedLocalizer["DontHavePermission"]);
            }

            var legalSupervisor = await _lookupClient.GetDefaultUser(DefaultUserType.Legal, TeamMemberType.LegalSupervisor);
            if (legalSupervisor == null)
            {
                return Result<InsertCaseDetailsResponse>.Error(_sharedLocalizer["DefaultLegalSupervisorIsRequired"]);
            }

            var technicalOffice =  await _lookupClient.GetDefaultUser(DefaultUserType.Study, TeamMemberType.TechnicalOffice);

            var userIds = new List<Guid?> { legalSecretary, legalSupervisor, technicalOffice };

            if (userIds.Where(x => x.HasValue).Select(x => x!.Value).Distinct().Count() != userIds.Count(x => x.HasValue))
            {
                return Result<InsertCaseDetailsResponse>.Error(_sharedLocalizer["TeamMembersUserIdsMustBeUnique"]);
            }
            #endregion
            #region validation
            var validator = new InsertCaseDetailsValidator(_sharedLocalizer, _unitOfWork);
            var validation = validator.Validate(request.Request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            #endregion
            var caseMapped = new Domain.Models.CaseModels.Case();
            var lKPleadingStage = _unitOfWork.Repository<Domain.Models.LookUps.PleadingStage>().GetAllAsNoTracking(x => x.Id == request.Request.LKPleadingStageId).FirstOrDefault();

            MapCaseData(caseMapped, request.Request, lKPleadingStage);

            await AddAttachmentsAsync(caseMapped, request.Request.CaseAttchments);
            await AddLawsuitRequestsAsync(caseMapped, request.Request.LawsuitRequestsDto);
            await AddCategoryAsync(caseMapped, request.Request.CategoryIds);
            await AddOpeningKeyAsync(caseMapped, request.Request.OpeningKeyIds);
            await AddTeamMembersAsync(caseMapped, legalSecretary, legalSupervisor, technicalOffice);
            await AddCaseRelations(caseMapped, caseMapped.Id, request.Request.CaseRelations);

            AddCaseStage(caseMapped, request.Request, lKPleadingStage);
            await _unitOfWork.Repository<Domain.Models.CaseModels.Case>().AddAsync(caseMapped);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var receivers = caseMapped.CaseTeamMembers
                .Where(x => x.UserId.HasValue)
                .Select(x => x.UserId!.Value.ToString())
                .Distinct()
                .ToList();

            if (receivers.Any())
            {
                await _notificationClient.SendManyNotifications(
                    NotificationHelper.CreateCaseNotification(
                        CaseNotificationType.InsertCaseDetails,
                        receivers,
                        caseMapped.Id,
                        _loggedInUser.ToString()));
            }

            return Result<InsertCaseDetailsResponse>.Success(new InsertCaseDetailsResponse { CaseId = caseMapped.Id }, _sharedLocalizer["AddedSuccessfully"]);

        }

        private void MapCaseData(Domain.Models.CaseModels.Case caseMapped, InsertCaseDetailsRequest request, Domain.Models.LookUps.PleadingStage pleadingStage)
        {
            var lkCaseStatus = _unitOfWork.Repository<Domain.Models.LookUps.LkCaseStatus>().GetAllAsNoTracking(x => x.Id == request.LKCaseStatusId).FirstOrDefault();
            caseMapped.CaseName = request.CaseName;
            caseMapped.SummaryOfTheLawsuit = request.SummaryOfTheLawsuit;
            caseMapped.LKSecertLevelId = request.LKSecertLevelId;
            caseMapped.LawsuitDescription = request.LawsuitDescription;
            caseMapped.Attribution = request.Attribution;
            caseMapped.CaseStatus = CaseStatus.Incoming;
            caseMapped.LKCourtTypeId = request.LKCourtTypeId;
            caseMapped.LKLawsuitTypeId = request.LKLawsuitTypeId;
            caseMapped.LawsuitDate = request.LawsuitDate;
            caseMapped.LKSecertLevelId = request.LKSecertLevelId;
            caseMapped.Judgment = request.Judgment;
            caseMapped.IsClaimed = true;
            caseMapped.Weight = 0;

            if (pleadingStage?.IsExecution == true)
            {
                if (pleadingStage.LKCaseStatus.LkCaseStatusType == LkCaseStatusType.Requset)
                {
                    caseMapped.ExecutionStatus = ExecutionStatus.SubmitRequest;
                }
                else
                    caseMapped.ExecutionStatus = ExecutionStatus.InProgress;


                //var executionRegulatoryDuration =  _unitOfWork.Repository<RegulatoryDuration>()
                //    .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.PerformanceClaim)
                //    .Select(r => new { r.Id, r.NumberOfDays })
                //    .FirstOrDefault();

                //if (executionRegulatoryDuration != null)
                //{
                //    var now = DateTime.Now;
                //    caseMapped.RegulatoryDurationId = executionRegulatoryDuration.Id;
                //    caseMapped.FromRegulatoryDuration = now;
                //    caseMapped.ToRegulatoryDuration = now.AddDays((double)executionRegulatoryDuration.NumberOfDays);
                //}
                //else
                //{
                //    caseMapped.RegulatoryDurationId = null;
                //    caseMapped.FromRegulatoryDuration = null;
                //    caseMapped.ToRegulatoryDuration = null;
                //}
            }
            else
            {

                if (pleadingStage.LKCaseStatus.LkCaseStatusType == LkCaseStatusType.Requset)
                {
                    caseMapped.PleadingStatus = PleadingStatus.SubmitRequest;
                }
                else
                    caseMapped.PleadingStatus = PleadingStatus.NoAction;


                caseMapped.RegulatoryDurationId = null;
                caseMapped.FromRegulatoryDuration = null;
                caseMapped.ToRegulatoryDuration = null;
            }

            #region code
            var random = new Random();
            var code = random.Next(0, 1000000).ToString("D6") + "#";

            caseMapped.Code = code;
            #endregion

        }
        private void AddCaseStage(Domain.Models.CaseModels.Case caseMapped, InsertCaseDetailsRequest request, Domain.Models.LookUps.PleadingStage lKPleadingStage)
        {
            var stage = new Domain.Models.CaseModels.CaseStage();
            var code = CodeGeneratorHelper.GenerateCode();

            stage.LKPleadingStageId = request.LKPleadingStageId;

            stage.LkCaseStatusId = request.LKCaseStatusId;
            stage.CaseStageStatus = CaseStageStatus.Inprogress;
            stage.Index = 0;
            stage.JudgmentNumber = request.JudgmentNumber;
            stage.ExectionDocument = request.ExectionDocument;
            stage.IsExecution = lKPleadingStage?.IsExecution ?? false;
            stage.CaseStageType = CaseStageType.Main;
            stage.CaseNumber = code;
            stage.IsClaimed = true;
            caseMapped.CaseStages.Add(stage);
        }
        private async Task AddLawsuitRequestsAsync(Domain.Models.CaseModels.Case caseMapped, IEnumerable<LawsuitRequestDto> LawsuitRequests)
        {
            if (LawsuitRequests == null || !LawsuitRequests.Any())
                return;

            foreach (var item in LawsuitRequests)
            {


                var Lawsuit = new Domain.Models.CaseModels.LawsuitRequest
                {
                    Description = item.LawsuitRequest

                };

                caseMapped.LawsuitRequests.Add(Lawsuit);
            }
        }
        private async Task AddAttachmentsAsync(Domain.Models.CaseModels.Case caseMapped, IEnumerable<CaseAttchmentsDto> attachments)
        {
            if (attachments == null || !attachments.Any())
                return;

            foreach (var item in attachments)
            {
                var filePath = await Upload.UploadFileSmartAsync(item.Attchment, _webHostEnvironment, $"case/{Guid.NewGuid()}CaseAttachments");

                var attachment = new Domain.Models.CaseModels.AttachmentCase
                {
                    FileName = Upload.GetFileName(item.Attchment.FileName),
                    FileUrl = filePath,
                    Note = item.Note,
                    Description = item.Description,
                    LkSecretLevelId = item.LkSecretLevelId,
                    LkAttachmentTypeId = item.LkAttachmentTypeId,
                    Name = item.Name,
                   // CaseId = caseMapped.Id,
                    CaseAttachmentType = CaseAttachmentType.Normal,
                    UrlType = UrlType.Legal,
                    IsAttachmentMain = false,

                };

                caseMapped.AttachmentCases.Add(attachment);
            }
        }
        private async Task AddCategoryAsync(Domain.Models.CaseModels.Case caseMapped, IEnumerable<Guid> ids)
        {
            if (ids == null || !ids.Any())
                return;

            foreach (var item in ids)
            {

                var category = new Domain.Models.CaseModels.CaseCategory
                {
                    CategoryId = item
                };

                caseMapped.CaseCategories.Add(category);
            }
        }
        private async Task AddOpeningKeyAsync(Domain.Models.CaseModels.Case caseMapped, IEnumerable<Guid> ids)
        {
            if (ids == null || !ids.Any())
                return;

            foreach (var item in ids)
            {

                var openingKey = new Domain.Models.CaseModels.CaseOpeningKey
                {
                    OpeningKeyId = item
                };

                caseMapped.CaseOpeningKeys.Add(openingKey);
            }
        }
        private async Task AddTeamMembersAsync(Case caseMapped, Guid? legalSecretary, Guid? legalSupervisor, Guid? technicalOffice)
        {
            caseMapped.CaseTeamMembers.Add(new CaseTeamMember
            {
                teamMemberChangeType = TeamMemberChangeType.Main,
                TeamMemberType = TeamMemberType.TechnicalOffice,
                IsActive = true,
                IsRepresntor = false,
                CaseMemberProgress = CaseMemberProgress.Finished,
                Index = 0,
                UserId = technicalOffice
            });

            caseMapped.CaseTeamMembers.Add(new CaseTeamMember
            {
                teamMemberChangeType = TeamMemberChangeType.Main,
                TeamMemberType = TeamMemberType.LegalSecretary,
                IsActive = true,
                IsRepresntor = false,
                CaseMemberProgress = CaseMemberProgress.InProgress,
                Index = 1,
                UserId = legalSecretary
            });

            caseMapped.CaseTeamMembers.Add(new CaseTeamMember
            {
                teamMemberChangeType = TeamMemberChangeType.Main,
                TeamMemberType = TeamMemberType.LegalSupervisor,
                IsActive = true,
                IsRepresntor = false,
                CaseMemberProgress = CaseMemberProgress.Pending,
                Index = 3,
                UserId = legalSupervisor
            });

        }

        private async Task AddCaseRelations(Case caseMapped, Guid caseId, IEnumerable<InsertCaseRelationRequest> caseRelations)
        {
            if (caseRelations == null || !caseRelations.Any())
                return;
            foreach (var item in caseRelations)
            {
                var relation = new Domain.Models.CaseModels.CaseRelation
                {
                    RelatedReferenceId = item.RelatedReferenceId,
                    CaseRelationReference = item.CaseRelationReference,
                    CaseId = caseId
                };
                caseMapped.CaseRelations.Add(relation);
            }
        }
    }
}
