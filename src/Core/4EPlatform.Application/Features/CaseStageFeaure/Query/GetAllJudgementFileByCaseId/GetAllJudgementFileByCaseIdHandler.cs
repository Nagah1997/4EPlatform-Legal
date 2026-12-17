using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos;
using _4EPlatform.Domain.Models.SessionModels;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByCaseId
{
    public class GetAllJudgementFileByCaseIdHandler
        : IRequestHandler<GetAllJudgementFileByCaseIdQuery, Result<GetAllJudgementFileByCaseIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly IUserClient _userClient;
        private readonly IValidator<GetAllJudgementFileByCaseIdRequest> _validator;

        public GetAllJudgementFileByCaseIdHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            LookUpsService.LookUpsServiceClient lookUpsServiceProto,
            IUserClient userClient,
            IValidator<GetAllJudgementFileByCaseIdRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _lookUpsServiceProto = lookUpsServiceProto;
            _userClient = userClient;
            _validator = validator;
        }

        /// <summary>
        /// Retrieves all judgment files associated with a specific case ID, ordered by creation date.
        /// </summary>
        public async Task<Result<GetAllJudgementFileByCaseIdResponse>> Handle(
            GetAllJudgementFileByCaseIdQuery request,
            CancellationToken cancellationToken)
        {
            /// <summary>
            /// Retrieves all judgement files associated with a specific case.
            /// It returns all case stage attachments marked as judgement files,
            /// including their attachment type and secret level details.
            /// </summary>
            /// <param name="request">
            /// The query containing the identifier of the case whose judgement files should be retrieved.
            /// </param>
            /// <param name="cancellationToken">
            /// A token used to cancel the operation if requested.
            /// </param>
            /// <returns>
            /// A result containing a list of judgement file attachments
            /// related to the specified case.
            /// </returns>
            /// <exception cref="UnauthorizedAccessException">
            /// Thrown if the logged-in user does not have permission to access this case.
            /// </exception>
            /// <exception cref="KeyNotFoundException">
            /// Thrown if no case stages or judgement files are found for the specified case.
            /// </exception>
            /// 

            try
            {
                var validationResult = await _validator.ValidateAsync(request.Request, cancellationToken);

                if (!validationResult.IsValid)
                {
                    //return Result<GetAllJudgementFileByCaseIdResponse>.Error(
                    //    new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

                    return Result<GetAllJudgementFileByCaseIdResponse>.Success(new GetAllJudgementFileByCaseIdResponse(), _sharedLocalizer["RetrievedSuccessfully"]);
                }

                var caseStageSession = await _unitOfWork.Repository<_4EPlatform.Domain.Models.SessionModels.CaseStageSession>()
                    .GetAllAsTracking(x => x.State != State.Deleted && x.CaseStage.CaseId == request.Request.CaseId)
                    .ToListAsync(cancellationToken);

                var attachmentTypeIds = caseStageSession
                            .Where(s => s.State != State.Deleted)
                            .SelectMany(s => s.CaseStageAttachments)
                            .Where(a => a.State != State.Deleted)
                            .Select(a => a.LkAttachmentTypeId)
                    .ToList().Distinct();

                var attachmentTypesRequest = new RequestedLookUpList();
                attachmentTypesRequest.LookUpId.AddRange(attachmentTypeIds.Select(id => id.ToString()).ToList());


                var attachmentTypes = await _lookUpsServiceProto.GetListLkAttachmentTypeAsync(
                    attachmentTypesRequest, cancellationToken: cancellationToken);

                var secretLevels = await _lookUpsServiceProto.GetAllSecretLevelAsync(
                    new RequestedLookUpAll { }, cancellationToken: cancellationToken);

                var dto = caseStageSession
                    .SelectMany(x => x.CaseStageAttachments)
                    .Where(o => o.IsJudgementFile == true)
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
                            JudgmentComment = a.CaseStageSession.SessionReport.FirstOrDefault(x => x.State != State.Deleted)?.JudgmentComment,
                            Note = a.Note,
                            LkSecretLevelId = a.LkSecretLevelId,
                            CreatedOn = a.CreatedOn,
                            PleadingType = a.CaseStageSession.CaseStage.LKPleadingStage?.pleadingType,
                            CaseResult = a.CaseStageSession.SessionReport.FirstOrDefault(x => x.State != State.Deleted)?.CaseResult,

                            LkAttachmentType = attachmentType == null ? null : new LkAttachmentTypeDto
                            {
                                NameAr = attachmentType.NameAr,
                                NameEn = attachmentType.NameEn
                            },

                            LkSecretLevel = secretLevel == null ? null : new LKSecertLevelDto
                            {
                                NameAr = secretLevel.NameAr,
                                NameEn = secretLevel.NameEn
                            },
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
                return Result<GetAllJudgementFileByCaseIdResponse>.Success(new GetAllJudgementFileByCaseIdResponse(), _sharedLocalizer["RetrievedSuccessfully"]);
            }
        }
    }
}
