using _4EPlatform.Application.Features.CaseStageFeaure.Command.AddJudgementFile;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.UpdateJudgementFile
{
    public class UpdateJudgementFileHandler : IRequestHandler<UpdateJudgementFileCommand, Result<UpdateJudgementFileResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IWebHostEnvironment _webHost;
        private readonly Guid _loggedInUser;
        public UpdateJudgementFileHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, IWebHostEnvironment webHost, IHttpContextAccessor httpContext)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _webHost = webHost;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContext);
        }
        /// <summary>
        /// Updates the judgment file record for a specific case stage, including file path and related metadata.
        /// </summary>
        public async Task<Result<UpdateJudgementFileResponse>> Handle(UpdateJudgementFileCommand request, CancellationToken cancellationToken)
        {
            var CaseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                                       .GetAllAsTracking(x => x.Id == request.Request.CaseStageId)
                                       .Include(x => x.CaseStageAttachments.Where(x => x.Id == request.Request.Id))
                                       .Include(x => x.Case)
                                       .ThenInclude(x => x.CaseTeamMembers.
                                                         Where(x => x.IsActive && x.teamMemberChangeType == TeamMemberChangeType.Main
                                                         && x.TeamMemberType == TeamMemberType.LegalRepresntor))
                                       .FirstOrDefaultAsync(cancellationToken);

            if (CaseStage == null)
                return Result<UpdateJudgementFileResponse>.NotFound(_stringLocalizer["CaseStageNotFound"]);

            var CaseStageAttachment = CaseStage.CaseStageAttachments.FirstOrDefault();
            var currentCase = CaseStage.Case;

            if (currentCase == null)
                return Result<UpdateJudgementFileResponse>.NotFound(_stringLocalizer["CaseNotFound"]);

            if (CaseStageAttachment == null)
                return Result<UpdateJudgementFileResponse>.NotFound(_stringLocalizer["CaseStageAttachmentNotFound"]);

            var oppositeStageType = CaseStage.IsExecution ?
                 StageTeamMemberType.Pleading
                : StageTeamMemberType.Execution;

            var activeMember = currentCase.CaseTeamMembers
                .FirstOrDefault();

            if (activeMember == null || activeMember.UserId != _loggedInUser)
                return Result<UpdateJudgementFileResponse>.Error(
                    _stringLocalizer["LegalRepresntorOnlyCanTakeAction"]);

            // SC-01 FIX: only a file uploaded in this request is accepted.
            // request.Request.FilePath (a path/URL sent by the client) is deliberately ignored,
            // so FileUrl can only ever point to a file the server itself stored.
            if (request.Request.File != null)
            {
                string filePath;
                try
                {
                    filePath = await Upload.UploadFileSmartAsync(request.Request.File, _webHost, "JudgementFiles");
                }
                catch (InvalidOperationException ex)
                {
                    // helper throws localization keys: TheFileIsEmpty, FileTypeIsNotAllowed, FileSizeIsTooLarge, ...
                    return Result<UpdateJudgementFileResponse>.Error(_stringLocalizer[ex.Message]);
                }

                CaseStageAttachment.FileUrl = filePath;
                CaseStageAttachment.FileName = Upload.GetFileName(request.Request.File.FileName);
                CaseStageAttachment.Name = Upload.GetFileName(request.Request.File.FileName);
            }

            CaseStageAttachment.LkSecretLevelId = request.Request.LkSecretLevelId;
            CaseStageAttachment.LkAttachmentTypeId = request.Request.LkAttachmentTypeId;
            CaseStageAttachment.Note = request.Request.Note;

            await _unitOfWork.Repository<CaseStageAttachment>().UpdateAsync(CaseStageAttachment);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<UpdateJudgementFileResponse>.Success(new UpdateJudgementFileResponse(), _stringLocalizer["UpdatedSuccessfully"]
            );
        }
    }
}