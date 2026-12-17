


using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.IClientGrpc.Transaction;
using _4EPlatform.Application.Protos.TransactionCaseProto;
using System.Dynamic;
using static _4EPlatform.Application.Features.Attachmets.Query.GetAllRelatedAttachmentsByCaseId.GetAllRelatedAttachmentsByCaseIdHandler;

namespace _4EPlatform.Application.Features.TransactionCaseFeater.Query.GetCaseCompletedData
{
    /// <summary>
    /// Handler for retrieving completed transaction case data and resolving associated attachments with lookup names.
    /// </summary>
    public class GetCaseCompletedDataHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer,
        ILookupClient _lookupClient, ITransactionClient _transactionClient, ILoginUserValidation _loginUserValidation)
        : IRequestHandler<GetCaseCompletedDataQuery, Result<GetCaseCompletedDataResponse>>
    {
        /// <summary>
        /// Handles retrieving the case completion data by integrating data from multiple sources.
        /// 
        /// The process includes:
        /// 
        /// - Fetching transaction-related completion data from the gRPC TransactionCase service,
        ///   including reference details and completion records.
        /// 
        /// - Mapping the transaction related response into a structured DTO,
        ///   ensuring safe parsing for identifiers and handling null scenarios.
        /// 
        /// - Retrieving all case attachments filtered by transaction attachment type,
        ///   and projecting them into a lightweight response model.
        /// 
        /// - Enriching attachment data by resolving lookup values:
        ///     • Attachment type names (Arabic & English)
        ///     • Secret level names (Arabic & English)
        /// </summary>
        /// <returns>
        /// Returns a <see cref="GetCaseCompletedDataResponse"/> that contains:
        /// - Transaction related completion information
        /// - Associated attachments with enriched lookup names
        /// </returns>
        public async Task<Result<GetCaseCompletedDataResponse>> Handle(GetCaseCompletedDataQuery request, CancellationToken cancellationToken)
        {
            var caseInfo = _unitOfWork.Repository<Domain.Models.CaseModels.Case>()
                .GetAllAsTracking(x => x.Id == request.CaseId)
                .FirstOrDefault(); 
            if(caseInfo == null)
            {
                return Result<GetCaseCompletedDataResponse>.Error( _sharedLocalizer["CaseNotFound"]);
            }
            #region checkLoginUserPremission

            var inTeamMemberValidation = _loginUserValidation.IsLoginUserInTeamMebmer(request.CaseId).Compile();
            var checkInTeamMember = caseInfo.CaseTeamMembers.Any(inTeamMemberValidation);
            if (!checkInTeamMember)
            {
                await _loginUserValidation.CheckLoginUserSecretLevel(null, null, request.CaseId);
            }
            #endregion
            var response = new GetCaseCompletedDataResponse();

            #region get data from proto

            var getTransactionRelateReponse =
                await _transactionClient.GetTransactionRelatedSafeAsync(request.CaseId, 4);
          
            if (getTransactionRelateReponse != null)
            {
                response.HaveData = getTransactionRelateReponse.Note != null ? true : false;
                response.TransactionRelatedId = Guid.TryParse(getTransactionRelateReponse.TransactionRelatedId, out var relatedId) ? relatedId : Guid.Empty;
                response.ReferenceId = Guid.TryParse(getTransactionRelateReponse.ReferenceId, out var referenceId) ? referenceId : Guid.Empty;
                response.Reference = getTransactionRelateReponse.Reference;
                response.TransactionRelatedStatus = getTransactionRelateReponse.TransactionRelatedStatus;
                response.Note = getTransactionRelateReponse.Note;
                response.TransactionsId = Guid.TryParse(getTransactionRelateReponse.TransactionsId, out var TransactionsId) ? TransactionsId : Guid.Empty;
                response.CreatedOn = DateTime.TryParse(getTransactionRelateReponse.CreatedOn, out var CreatedOn) ? CreatedOn : null;
            }

            #endregion
            var attchments = _unitOfWork.Repository<Domain.Models.CaseModels.AttachmentCase>().GetAllAsNoTracking(x=>
            x.CaseId == request.CaseId  && 
            x.CaseAttachmentType == CaseAttachmentType.Completed)
                .Select(x=> new AttachmentCaseDto
                {
                    Id = x.CaseId,
                    FileName = x.FileName,
                    CaseAttachmentType = x.CaseAttachmentType,
                    UrlType = x.UrlType,
                    Description = x.Description,
                    FileUrl = x.FileUrl,
                    IsAttachmentMain = x.IsAttachmentMain,
                    LkAttachmentTypeId = x.LkAttachmentTypeId,
                    LkSecretLevelId = x.LkSecretLevelId,
                    Name = x.Name,
                    Note = x.Note,
                    
                })
                .ToList();
            #region Map lk Name
            if (attchments.Any())
            {
                var attchmenttypeIds = new List<string>();
                var lkSecertLevelIds = new List<string>();

                attchmenttypeIds.AddRange(attchments?.Select(a => a.LkAttachmentTypeId.ToString()));
                lkSecertLevelIds.AddRange(attchments?.Select(a => a.LkSecretLevelId.ToString()));

                var attchmenttype = await _lookupClient.GetListLkAttachmentTypeAsync(attchmenttypeIds.Distinct().ToList());

                var attchmenttypeDict = attchmenttype.ToDictionary(
                    u => u.Id,
                    u => new AttchmentTypeInfoDto
                    {
                        NameAr = u.NameAr,
                        NameEn = u.NameEn,
                    },
                    StringComparer.OrdinalIgnoreCase);

                var secertLevels = await _lookupClient.GetListOfSecretLevelAsync(lkSecertLevelIds.Distinct().ToList());

                var secertLevelsDict = secertLevels.ToDictionary(
                    u => u.Id,
                    u => new AttchmentTypeInfoDto
                    {
                        NameAr = u.NameAr,
                        NameEn = u.NameEn,
                    },
                    StringComparer.OrdinalIgnoreCase);

                MapAttchmentTypeForDto(attchments, attchmenttypeDict);
                MapSecertLevelForDto(attchments, secertLevelsDict);

            }
            #endregion

            response.Attachments = attchments;

            return Result<GetCaseCompletedDataResponse>.Success(response, _sharedLocalizer["RetrivedSuccessfully"]);


        }

        private void MapAttchmentTypeForDto(
 List<AttachmentCaseDto> attachments,
 Dictionary<string, AttchmentTypeInfoDto> attchmenttypeDict)
        {
            foreach (var att in attachments)
            {
                attchmenttypeDict.TryGetValue(att.LkAttachmentTypeId.ToString().ToLower(), out var dto);
                att.LkAttachmentTypeNameEn = dto?.NameEn;
                att.LkAttachmentTypeNameAr = dto?.NameAr;
            }
        }
        private void MapSecertLevelForDto(
 List<AttachmentCaseDto> attachments,
 Dictionary<string, AttchmentTypeInfoDto> secertLevelsDict)
        {
            foreach (var att in attachments)
            {
                secertLevelsDict.TryGetValue(att.LkSecretLevelId.ToString().ToLower(), out var dto);
                att.LkSecretLevelNameEn = dto?.NameEn;
                att.LkSecretLevelNameAr = dto?.NameAr;
            }
        }
    }
}
