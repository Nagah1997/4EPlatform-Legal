using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByCaseId;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos;
namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByNewsPaperIds
{
    public class GetAllJudgementFileByNewsPaperIdsHandler
        : IRequestHandler<GetAllJudgementFileByNewsPaperIdsQuery, Result<GetAllJudgementFileByCaseIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly IUserClient _userClient;

        public GetAllJudgementFileByNewsPaperIdsHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            LookUpsService.LookUpsServiceClient lookUpsServiceProto,
            IUserClient userClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _lookUpsServiceProto = lookUpsServiceProto;
            _userClient = userClient;
        }

        /// <summary>
        /// Retrieves all judgment files associated with the provided newspaper IDs.
        /// </summary>
        public async Task<Result<GetAllJudgementFileByCaseIdResponse>> Handle(
            GetAllJudgementFileByNewsPaperIdsQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var newspaperIds = request.Request.NewsPaperIds ?? new List<Guid>();

                var attachments = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStageAttachment>()
                    .GetAllAsNoTracking(a => a.State != State.Deleted 
                        && a.IsJudgementFile == true 
                        && a.CaseStageSession != null
                        && a.CaseStageSession.CaseStage.CaseId == request.Request.CaseId
                        && newspaperIds.Contains(a.Id))
                    .Select(a => new 
                    {
                        a.Id,
                        a.FileName,
                        a.Name,
                        a.FileUrl,
                        a.LkAttachmentTypeId,
                        a.Description,
                        a.Note,
                        a.LkSecretLevelId,
                        a.CreatedOn,
                        PleadingType = a.CaseStageSession.CaseStage.LKPleadingStage != null ? (pleadingType?)a.CaseStageSession.CaseStage.LKPleadingStage.pleadingType : null,
                        SessionReport = a.CaseStageSession.SessionReport.FirstOrDefault(x => x.State != State.Deleted)
                    })
                    .ToListAsync(cancellationToken);

                if (!attachments.Any())
                {
                    return Result<GetAllJudgementFileByCaseIdResponse>.Success(new GetAllJudgementFileByCaseIdResponse { Dto = new List<GetAllJudgementFileByCaseIdDto>() });
                }

                var attachmentTypeIds = attachments
                    .Where(a => a.LkAttachmentTypeId != null)
                    .Select(a => a.LkAttachmentTypeId.Value)
                    .Distinct()
                    .ToList();

                var attachmentTypesRequest = new RequestedLookUpList();
                attachmentTypesRequest.LookUpId.AddRange(attachmentTypeIds.Select(id => id.ToString()).ToList());

                var attachmentTypes = await _lookUpsServiceProto.GetListLkAttachmentTypeAsync(
                    attachmentTypesRequest, cancellationToken: cancellationToken);

                var secretLevels = await _lookUpsServiceProto.GetAllSecretLevelAsync(
                    new RequestedLookUpAll { }, cancellationToken: cancellationToken);

                var dto = attachments
                    .Select(a =>
                    {
                        var attachmentType = attachmentTypes.LookUpData
                            .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());

                        var secretLevel = secretLevels.LookUpData
                            .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());

                        return new GetAllJudgementFileByCaseIdDto
                        {
                            Id = a.Id,
                            FileName = a.FileName,
                            Name = a.Name,
                            FileUrl = a.FileUrl,
                            LkAttachmentTypeId = a.LkAttachmentTypeId,
                            Description = a.Description,
                            JudgmentComment = a.SessionReport?.JudgmentComment,
                            Note = a.Note,
                            LkSecretLevelId = a.LkSecretLevelId,
                            CreatedOn = a.CreatedOn,
                            PleadingType = a.PleadingType,
                            CaseResult = a.SessionReport?.CaseResult,

                            LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                            {
                                NameAr = attachmentType.NameAr,
                                NameEn = attachmentType.NameEn
                            },

                            LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                            {
                                NameAr = secretLevel.NameAr,
                                NameEn = secretLevel.NameEn
                            }
                        };
                    })
                    .ToList();

                return Result<GetAllJudgementFileByCaseIdResponse>.Success(
                    new GetAllJudgementFileByCaseIdResponse
                    {
                        Dto = dto
                    });
            }
            catch (Exception ex)
            {
                return Result<GetAllJudgementFileByCaseIdResponse>.Error(ex.Message);
            }
        }
    }
}
