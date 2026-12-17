using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos;
using _4EPlatform.Application.Features.SessionReportFeature.Query.GetSessionReportById.Dtos;
using _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.LookupsProto.Protos;
using _4EPlatform.Domain.Models.SessionModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace _4EPlatform.Application.Features.SessionReportFeature.Query.GetSessionReportById
{
    /// <summary>
    /// Handler for processing <see cref="GetSessionReportByIdQuery"/> to retrieve session report details by id.
    /// </summary>
    public class GetSessionReportByIdHandler : IRequestHandler<GetSessionReportByIdQuery, Result<GetSessionReportByIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly IValidator<GetSessionReportByIdRequest> _validator;

        public GetSessionReportByIdHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            LookUpsService.LookUpsServiceClient lookUpsServiceProto,
            IValidator<GetSessionReportByIdRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _lookUpsServiceProto = lookUpsServiceProto;
            _validator = validator;
        }

        public async Task<Result<GetSessionReportByIdResponse>> Handle(GetSessionReportByIdQuery request, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Retrieves the details of a specific session report.
            /// It includes session result, judgment details, notes,
            /// and all attachments associated with the report.
            /// </summary>
            /// <param name="sessionReportId">The unique identifier of the session report.</param>
            /// <returns>
            /// A result containing the session report details including
            /// judgment information and related attachments.
            /// </returns>
            /// <exception cref="UnauthorizedAccessException">
            /// Thrown if the logged-in user does not have permission to access this case data.
            /// </exception>
            try
            {
                var validationResult = await _validator.ValidateAsync(request.Request, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return Result<GetSessionReportByIdResponse>.Error(
                        new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
                }

                var sessionReport = await _unitOfWork.Repository<SessionReport>()
                    .GetAllAsTracking(x => x.State != State.Deleted && x.Id == request.Request.SessionReportId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (sessionReport is null)
                {
                    return Result<GetSessionReportByIdResponse>.Error(_sharedLocalizer["NotFound"]);
                }

                var attachmentTypes = await _lookUpsServiceProto.GetListLkAttachmentTypeAsync(
                    new RequestedLookUpList { }, cancellationToken: cancellationToken);

                var secretLevels = await _lookUpsServiceProto.GetAllSecretLevelAsync(
                    new RequestedLookUpAll { }, cancellationToken: cancellationToken);

                var dto = new GetSessionReportByIdDto
                {
                    ReturnCaseDuration = sessionReport.ReturnCaseDuration,
                    SessionResult = sessionReport.SessionResult,
                    SummeryJudgmenType = sessionReport.SummeryJudgmenType,
                    CaseStageSessionId = sessionReport.CaseStageSessionId,
                    IsAttended = sessionReport.IsAttended,
                    JudmentStatus = sessionReport.JudmentStatus,
                    CaseResult = sessionReport.CaseResult,
                    JudgmentComment = sessionReport.JudgmentComment,
                    Notes = sessionReport.Notes,
                    Attachment = sessionReport.SessionReportAttachments.Select(a =>
                    {
                        var attachmentType = attachmentTypes.LookUpData
                            .FirstOrDefault(t => t.Id == a.LkAttachmentTypeId.ToString());

                        var secretLevel = secretLevels.LookUpData
                            .FirstOrDefault(sl => sl.Id == a.LkSecretLevelId.ToString());

                        return new GetSessionReportByIdAttachmentDto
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
                    }).ToList() ?? new List<GetSessionReportByIdAttachmentDto>(),
                    Reason= sessionReport.Reason,
                    DeleySessionDate = sessionReport.NewSessions?.SessionDate,
                    DeleySessionTime = sessionReport.NewSessions ?.SessionTime,
                    DateExchangeMemo = sessionReport.NewSessions ?.DateExchangeMemo,
                };

                return Result<GetSessionReportByIdResponse>.Success(new GetSessionReportByIdResponse
                {
                    Dto = dto
                });
            }
            catch (Exception ex)
            {
                return Result<GetSessionReportByIdResponse>.Error(_sharedLocalizer["ErrorOccurred"] + ": " + ex.Message);
            }
        }
    }
}