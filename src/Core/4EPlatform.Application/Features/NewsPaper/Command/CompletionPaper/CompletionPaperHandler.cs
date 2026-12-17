using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.NewsPaper.Command.CompletionPaper
{
    /// <summary>
    /// Handler for processing <see cref="CompletionPaperCommand"/> to complete a newspaper submission.
    /// </summary>
    public class CompletionPaperHandler(
        IUnitOfWork _unitOfWork,
        IHttpContextAccessor _httpContextAccessor,
        ITeamMemberRefeeral teamMemberRefeeral,
        IStringLocalizer<SharedResource> _sharedLocalizer, ILoginUserValidation _loginUserValidation,
        IWebHostEnvironment _webHostEnvironment) : IRequestHandler<CompletionPaperCommand, Result<CompletionPaperResponse>>
    {
        public async Task<Result<CompletionPaperResponse>> Handle(CompletionPaperCommand request, CancellationToken cancellationToken)
        {
            Guid _loginUserID= LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            var paper = _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsTracking(x => x.Id == request.Request.PaperId).FirstOrDefault();
            if (paper == null)
                return Result<CompletionPaperResponse>.Error(_sharedLocalizer["CaseStageSessionNotFound"]);


            var checkInTeamMember = paper.Case.CaseTeamMembers.Any(_loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive((Guid)paper.Case.Id).Compile());
            if (!checkInTeamMember || paper.CaseStageSessionId == null)
            {
                return Result<CompletionPaperResponse>.Error(_sharedLocalizer["DontHavePermission"]);
            }
            if (paper.CaseNewsPaperType != CaseNewsPaperType.NewPaper)
            {
                return Result<CompletionPaperResponse>.Error(_sharedLocalizer["MustBeIsNewPaper"]);
            }
            if (paper?.CaseStage?.LkCaseStatus?.LkCaseStatusType != LkCaseStatusType.Requset)
            {
                return Result<CompletionPaperResponse>.Error(_sharedLocalizer["MustPaperIsRequest"]);
            }
            if (paper.CaseStage.LKPleadingStage.IsExecution)
            {
                paper.Case.ExecutionStatus = ExecutionStatus.EnterRequest;
            }
            else
            {
                paper.Case.PleadingStatus = PleadingStatus.EnterRequest;
            }
            if (request.Request.AttachmentDtos.Any())
            {
                foreach (var item in request.Request.AttachmentDtos)
                {
                    var FilePath = await Upload.UploadFileSmartAsync(item.Attachment, _webHostEnvironment, $"NewsPaperAttav=chment");
                    paper.CaseNewsPaperAttachments.Add(new CaseNewsPaperAttachment
                    {
                        Name = item.Name,
                        FileName = Upload.GetFileName(item.Attachment.FileName),
                        FileUrl = FilePath,
                        Description = item.Description,
                        Note = item.Note,
                        LkAttachmentTypeId = item.LKAttachmentTypeId,
                        LkSecretLevelId = item.LKSecretLevelId,
                    });
                }
            }
            var study = paper.Case.CaseTeamMembers.Where(x => x.IsActive && x.TeamMemberType == TeamMemberType.LegalStudy
            && x.teamMemberChangeType == TeamMemberChangeType.Main)
                .FirstOrDefault();
            if (study == null)
            {
                return Result<CompletionPaperResponse>.Error(_sharedLocalizer["NotHaveLagelStudy"]);
            }
            study.CaseMemberProgress = CaseMemberProgress.InProgress;
            paper.CaseTeamMemberId = study.Id;

            paper.Histories.Add(new History
            {
                ToTeamMemberId = study.Id,
                Note = request.Request.Note,
                CaseNewsPaperId = paper.Id,
                Action = HistoryAction.Completion,
                FromMemberType = TeamMemberType.LegalRepresntor,
            });
            paper.Case.CaseReferrals.Add(new CaseReferral
            {
                CaseNewsPaperID = paper.Id,
                MemberAction = MemberAction.Completion,
                Note = request.Request.Note,
                TeamMemberType = TeamMemberType.LegalStudy,
                CaseId = paper.Case.Id,
                FreomTeammemberType = await teamMemberRefeeral.GetRoleForLogiinUser(paper.Case.Id),
                CreatedBy = _loginUserID,
                CreatedOn = DateTime.Now,
            });

            paper.IsFinished = false;
            paper.CaseStatus = CaseStatus.UnderPreparation;

            await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(paper);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();



            return Result<CompletionPaperResponse>.Success(
                new CompletionPaperResponse() { },
            _sharedLocalizer["UpdatedSuccessfully"]);

        }
    }
}
