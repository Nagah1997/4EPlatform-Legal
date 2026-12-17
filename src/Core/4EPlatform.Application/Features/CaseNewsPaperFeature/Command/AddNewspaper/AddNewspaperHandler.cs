using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaper.Validator;
using _4EPlatform.Application.IClientGrpc.Defense;
using _4EPlatform.Application.Proto.LegalDefense;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaper
{
    /// <summary>
    /// Handler for processing <see cref="AddCaseNewspaperCommand"/> to attach a new newspaper entry to a case stage.
    /// </summary>
    public class AddNewspaperHandler : IRequestHandler<AddCaseNewspaperCommand, Result<AddNewspaperResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IDefenseClient _defenseClient;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;
        private readonly IWebHostEnvironment _hosting;


        public AddNewspaperHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, IDefenseClient defenseClient, IHttpContextAccessor httpContext, INotificationClient notificationClient, IWebHostEnvironment hosting)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _defenseClient = defenseClient;
            _notificationClient = notificationClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContext);
            _hosting = hosting;
        }
        public async Task<Result<AddNewspaperResponse>> Handle(AddCaseNewspaperCommand request, CancellationToken cancellationToken)
        {
            var ValidateCase = await new AddNewspaperRequestValidator(_stringLocalizer).ValidateAsync(request.Request, cancellationToken);

            if (!ValidateCase.IsValid)
                return Result.Error(new ErrorList(ValidateCase.Errors.Select(e => e.ErrorMessage).ToList()));

            var CaseEntity = await _unitOfWork.Repository<Case>()
                                              .GetAllAsTracking(x => x.Id == request.Request.CaseId)
                                              .FirstOrDefaultAsync(cancellationToken);
            if (CaseEntity is null)
                return Result.NotFound(_stringLocalizer["CaseNotFound"]);


            var CaseStageEntity = CaseEntity.CaseStages.FirstOrDefault(x => x.Id == request.Request.CaseStageId);

            if (CaseStageEntity is null)
                return Result.NotFound(_stringLocalizer["NotFoundCaseStage"]);

            var Check = await CheckNewspaperExistInCaseStage(CaseStageEntity, request.Request.CaseStageSessionId);

            if (!Check)
                return Result.Error(new ErrorList(new List<string> { _stringLocalizer["NewspaperAlreadyExistInCaseStage"] }));


            var LegalStudyTeamMember = CaseEntity.CaseTeamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalStudy && x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main)
                                                      .FirstOrDefault();

            if (LegalStudyTeamMember is null)
                return Result.NotFound(_stringLocalizer["LegalStudyNotFound"]);

            var loginedInUserRole = CaseEntity.CaseTeamMembers.Where(x => x.UserId == _loggedInUser).Select(x => x.TeamMemberType).ToList();
            if (!loginedInUserRole.Any(x => x == TeamMemberType.LegalStudy || x == TeamMemberType.LegalRepresntor))
                return Result.Unauthorized(_stringLocalizer["YouAreNotStudierOrRepersentor"]);

            var NewspaperEntity = new CaseNewsPaper
            {
                CaseId = request.Request.CaseId,
                CaseStageId = request.Request.CaseStageId,
                CaseStageSessionId = request.Request.CaseStageSessionId,
                TemplateId = request.Request.TemplateId,
                Description = request.Request.NewsPaperTemplateContent,
                CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                CaseStatus = CaseStatus.UnderStudy,
                SourceType = request.Request.SourceType.GetValueOrDefault(),
                Name = request.Request.Name,
                FieldContained = request.Request.FieldContained,
                CaseTeamMemberId = LegalStudyTeamMember.Id,
            };
            if (request.Request.TemplateId != null)
                await AddCaseNewsPaperDepartmentHelper.Add(NewspaperEntity, request.Request.CaseNewsPaperDepartments, _hosting);

            if (request.Request.Attachment != null)
            {
                var filePath = await Upload.UploadFileSmartAsync(request.Request.Attachment, _hosting, folderName: "CaseStageDocs");
                NewspaperEntity.FilePath = filePath;
            }

            LegalStudyTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;


            if (CaseStageEntity.IsExecution == true && CaseStageEntity.LKPleadingStage.pleadingType == pleadingType.SubmittingAPerformanceClaim)
            {
                if (CaseEntity.ToRegulatoryDuration > DateTime.Now)
                {
                    var duretion = await _unitOfWork.Repository<RegulatoryDuration>()
                                              .GetAllAsTracking(x => x.regulatoryDurationType == RegulatoryDurationType.PerformanceClaim)
                                              .FirstOrDefaultAsync(cancellationToken);

                    CaseEntity.RegulatoryDurationId = duretion.Id;
                    CaseEntity.FromRegulatoryDuration = DateTime.Now;
                    CaseEntity.ToRegulatoryDuration = DateTime.Now.AddDays((double)duretion.NumberOfDays);

                }
            }

            await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(LegalStudyTeamMember);
            await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(NewspaperEntity);



            var Response = await _defenseClient.AddNewDefenseAsync(new RequestedAddDefenceMessage
            {
                NewspaperId = NewspaperEntity.Id.ToString(),
                ReferenceDefence = (int)ReferenceDefense.Legal,
                UserID = _loggedInUser.ToString(),
            });

            if (Response.IsSucces)
            {
                foreach (var DefenceId in Response.DefenceID)
                {
                    var CaseDefenseEntity = new CaseNewsPaperDefense()
                    {

                        CaseNewsPaperId = NewspaperEntity.Id,
                        DefenseId = Guid.Parse(DefenceId),
                    };
                    await _unitOfWork.Repository<CaseNewsPaperDefense>().AddAsync(CaseDefenseEntity);
                }
            }

            CaseEntity.CaseStatus = CaseStatus.UnderStudy;

            if (request.Request.Code != null)
            {
                CaseEntity.Code = request.Request.Code;
                CaseStageEntity.CaseNumber = request.Request.Code;
            }
            await _unitOfWork.Repository<Case>().UpdateAsync(CaseEntity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var ReceiversIds = new List<string?>();


            var pleading = CaseStageEntity.LKPleadingStage?.pleadingType;

            return Result.Success(new AddNewspaperResponse() { NewspaperId = NewspaperEntity.Id }, _stringLocalizer["AddedSuccessfully"]);

        }

        private async Task<bool> CheckNewspaperExistInCaseStage(Domain.Models.CaseModels.CaseStage caseStage, Guid? caseStageSessionId)
        {
            return (caseStageSessionId == null && caseStage.CaseNewsPapers.Count(x => x.CaseNewsPaperType != CaseNewsPaperType.ExecutionProccessMemo) == 0);
        }
    }
}
