using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos;
using _4EPlatform.Application.Features.SessionReportFeature.Query.GetSessionReportById.Dtos;
using _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.LookupsProto.Protos;
using _4EPlatform.Domain.Models.SessionModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace _4EPlatform.Application.Features.SessionReportFeature.Query.GetAllAttachementBySessionReportId
{
    /// <summary>
    /// Handler for processing <see cref="GetAllAttachementBySessionReportIdQuery"/> to fetch attachments of a session report.
    /// </summary>
    public class GetAllAttachementBySessionReportIdHandler
           : IRequestHandler<GetAllAttachementBySessionReportIdQuery, Result<GetAllAttachementBySessionReportIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly IValidator<GetAllAttachementBySessionReportIdRequest> _validator;

        public GetAllAttachementBySessionReportIdHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            LookUpsService.LookUpsServiceClient lookUpsServiceProto,
            IValidator<GetAllAttachementBySessionReportIdRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _lookUpsServiceProto = lookUpsServiceProto;
            _validator = validator;
        }

        public async Task<Result<GetAllAttachementBySessionReportIdResponse>> Handle(
            GetAllAttachementBySessionReportIdQuery request,
            CancellationToken cancellationToken)
        {
            /// <summary>
            /// Retrieves all judgment files associated with a specific case.
            /// These files represent official judgment-related attachments
            /// across different case stages.
            /// </summary>
            /// <param name="caseId">The unique identifier of the case.</param>
            /// <returns>
            /// A result containing a list of judgment files with attachment type
            /// and secret level information.
            /// </returns>
            /// <exception cref="UnauthorizedAccessException">
            /// Thrown if the logged-in user does not have permission to access the case.
            /// </exception>
            /// 
            try
            {
                var validationResult = await _validator.ValidateAsync(request.Request, cancellationToken);

                if (!validationResult.IsValid)
                {
                    //return Result<GetAllAttachementBySessionReportIdResponse>.Error(
                    //    new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

                    return Result<GetAllAttachementBySessionReportIdResponse>.Success(new GetAllAttachementBySessionReportIdResponse(), _sharedLocalizer["RetrievedSuccessfully"]);
                }

                var sessionReport = await _unitOfWork.Repository<SessionReport>()
                    .GetAllAsTracking(x => x.State != State.Deleted && x.Id == request.Request.SessionReportId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (sessionReport is null)
                {
                    return Result<GetAllAttachementBySessionReportIdResponse>.Success(new GetAllAttachementBySessionReportIdResponse(), _sharedLocalizer["RetrievedSuccessfully"]);
                }

                var attachmentTypes = await _lookUpsServiceProto.GetListLkAttachmentTypeAsync(
                    new RequestedLookUpList { }, cancellationToken: cancellationToken);

                var secretLevels = await _lookUpsServiceProto.GetAllSecretLevelAsync(
                    new RequestedLookUpAll { }, cancellationToken: cancellationToken);

                var dto = sessionReport.SessionReportAttachments
                    .Select(a =>
                    {
                        var attachmentType = attachmentTypes.LookUpData
                            .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());

                        var secretLevel = secretLevels.LookUpData
                            .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());

                        return new GetAllAttachementBySessionReportIdDto
                        {
                            Id = a.Id,
                            FileName = a.FileName,
                            Name = a.Name,
                            FileUrl = a.FileUrl,
                            LkAttachmentTypeId = a.LkAttachmentTypeId,
                            Description = a.Description,
                            Note = a.Note,
                            LkSecretLevelId = a.LkSecretLevelId,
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
                    .ToList() ?? new List<GetAllAttachementBySessionReportIdDto>();

                return Result<GetAllAttachementBySessionReportIdResponse>.Success(
                    new GetAllAttachementBySessionReportIdResponse
                    {
                        Dto = dto
                    });
            }
            catch (Exception ex)
            {
                return Result<GetAllAttachementBySessionReportIdResponse>.Error(
                    _sharedLocalizer["ErrorOccurred"] + ": " + ex.Message);
            }
        }
    }
}