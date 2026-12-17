using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.Application.Features.Referral.Command.Validation;
using _4EPlatform.Application.Features.Referral.DTO;

namespace _4EPlatform.Application.Features.Referral.Query.GetAllReferralNotes
{
    /// <summary>
    /// Handler for processing <see cref="GetAdditionalFilesAndReferralNotesQuery"/> to retrieve referral notes and attached files.
    /// </summary>
    public class GetAdditionalFilesAndReferralNotesHandler : IRequestHandler<GetAdditionalFilesAndReferralNotesQuery, Result<GetAdditionalFilesAndReferralNotesResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _RefferalResourceLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly IUserClient _userClient;
        private readonly ILookupClient _lookUpsServiceProto;
        private readonly IValidateUserLevelSecret _validateUserLevelSecret;
        private ResponsePagination _responsePaginationAttachment;
        private ResponsePagination _responsePaginationReferal;

        public GetAdditionalFilesAndReferralNotesHandler(
            IUnitOfWork unitOfWork,
            IWebHostEnvironment hosting,
            IStringLocalizer<SharedResource> RefferalResourceLocalizer,
            IMapper mapper,
            IHttpContextAccessor _httpContextAccessor,
            IUserClient userClient,
            ILookupClient lookUpsServiceProto,
            IValidateUserLevelSecret validateUserLevelSecret)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _RefferalResourceLocalizer = RefferalResourceLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _userClient = userClient;
            _lookUpsServiceProto = lookUpsServiceProto;
            _validateUserLevelSecret = validateUserLevelSecret;
            _responsePaginationAttachment = new ResponsePagination();
            _responsePaginationReferal = new ResponsePagination();
        }

        public async Task<Result<GetAdditionalFilesAndReferralNotesResponse>> Handle(GetAdditionalFilesAndReferralNotesQuery query, CancellationToken cancellationToken)
        {
            var validation = new GetAllReferralNotesDTOValidation(_RefferalResourceLocalizer);
            var validationResult = validation.Validate(query._dto);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

            var TeamMember = _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsNoTracking(x => x.CaseId == query._dto.CaseId && x.UserId == _loggedInUser)
                .FirstOrDefault();

            if (TeamMember == null)
                await _validateUserLevelSecret.CheckSecretLevel(query._dto.CaseId);

            var ReferralNotes = _unitOfWork.Repository<CaseReferral>()
                .GetAllAsNoTracking(x => x.CaseId == query._dto.CaseId
                    && (x.UserId == _loggedInUser || x.CreatedBy == _loggedInUser
                        || x.TeamMemberType == TeamMember.TeamMemberType
                        || (x.UserId == null && x.TeamMemberType == null))
                    && x.MemberAction == MemberAction.Referral,
                    query._dto.ReferalPageNumber,
                    query._dto.ReferalPageSize,
                    ref _responsePaginationReferal)
                .ToList();

            if (ReferralNotes == null)
                return Result<GetAdditionalFilesAndReferralNotesResponse>.Success(new GetAdditionalFilesAndReferralNotesResponse(), _RefferalResourceLocalizer["RetrievedSuccessfully"]);

            if (ReferralNotes.Any(a => a.UserId == null && _loggedInUser != a.CreatedBy))
            {
                foreach (var item in ReferralNotes)
                    item.UserId = _loggedInUser;
            }

            var caseTeamMembers = _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsNoTracking(x => x.CaseId == query._dto.CaseId
                    && x.teamMemberChangeType == TeamMemberChangeType.Main
                    && x.IsActive)
                .ToList();

            var userIds = ReferralNotes
                .SelectMany(x => new[] { x.CreatedBy.ToString(), x.UserId.HasValue ? x.UserId.Value.ToString() : null })
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            var teamMemberUserIds = caseTeamMembers
                .Where(m => m.UserId.HasValue)
                .Select(m => m.UserId!.Value.ToString())
                .ToList();

            userIds = userIds.Union(teamMemberUserIds).Distinct().ToList();

            var users = await _userClient.GetUsersByIds(userIds);

            var usersDict = users.ToDictionary(
                x => x.UserId.ToLower(),
                x => x);

            var ReferralNotesresult = ReferralNotes.Select(x =>
            {
                usersDict.TryGetValue(x.CreatedBy.ToString().ToLower(), out var fromUser);

                ResponseGetUserById? toUser = null;
                if (x.UserId.HasValue)
                {
                    usersDict.TryGetValue(x.UserId.Value.ToString().ToLower(), out toUser);
                }
                else if (x.TeamMemberType.HasValue)
                {
                    var matchedMember = caseTeamMembers
                        .FirstOrDefault(m => m.TeamMemberType == x.TeamMemberType);

                    if (matchedMember?.UserId != null)
                        usersDict.TryGetValue(matchedMember.UserId.Value.ToString().ToLower(), out toUser);
                }

                return new GetAllReferralNotesResponseDTO
                {
                    Id = x.Id,

                    FromUserId = x.CreatedBy,
                    FromUserName = fromUser != null
                        ? $"{fromUser.FirstName} {fromUser.SecondName} {fromUser.ThirdName} {fromUser.FourthName}"
                        : "Unknown User",
                    FromUserImage = fromUser?.ImgUrl ?? "no Photo",
                    FromUserRole = x.FreomTeammemberType,

                    ToUserId = toUser != null && Guid.TryParse(toUser.UserId, out var toGuid)
                        ? toGuid
                        : Guid.Empty,
                    ToUserName = toUser != null
                        ? $"{toUser.FirstName} {toUser.SecondName} {toUser.ThirdName} {toUser.FourthName}"
                        : $"Sent To {x.TeamMemberType?.ToString() ?? "AllTeamMember"}",
                    ToUserImage = toUser?.ImgUrl ?? "no Photo",
                    ToUserRole = x.TeamMemberType,

                    Note = x.Note,
                    MemberAction = x.MemberAction,
                    CreatedAt = x.CreatedOn
                };
            }).ToList();

            var attachments = await _unitOfWork.Repository<AttachmentCase>()
                .GetAllAsNoTracking(x => x.CaseId == query._dto.CaseId && x.IsAttachmentMain == false,
                    query._dto.DocumentPageNumber, query._dto.DocumentPageSize, ref _responsePaginationAttachment)
                .ToListAsync();

            if (attachments == null)
                return Result<GetAdditionalFilesAndReferralNotesResponse>.Success(new GetAdditionalFilesAndReferralNotesResponse(), _RefferalResourceLocalizer["RetrievedSuccessfully"]);

            var secretLevelIds = attachments.Where(x => x.LkSecretLevelId.HasValue)
                .Select(x => x.LkSecretLevelId.ToString())
                .Distinct()
                .ToList();

            var secretLevelsData = await _lookUpsServiceProto.GetListOfSecretLevelAsync(secretLevelIds);
            var secretLevelDictionary = secretLevelsData.ToDictionary(x => x.Id, x => new { x.NameAr, x.NameEn });

            var attachmentTypeIds = attachments.Where(x => x.LkAttachmentTypeId.HasValue)
                .Select(x => x.LkAttachmentTypeId.ToString())
                .Distinct()
                .ToList();

            var attachmentTypeData = await _lookUpsServiceProto.GetListLkAttachmentTypeAsync(attachmentTypeIds);
            var attachmentTypeDictionary = attachmentTypeData.ToDictionary(x => x.Id, x => new { x.NameAr, x.NameEn });

            var resultattachments = attachments.Select(x => new GetAllAdditionAttachmentDTO
            {
                AttachmentId = x.Id,
                FileName = x.FileName,
                Name = x.Name,
                FileUrl = x.FileUrl,
                Note = x.Note,
                Description = x.Description,
                LkAttachmentTypeId = x.LkAttachmentTypeId,
                lkAttachmentTypeAr = attachmentTypeDictionary.TryGetValue(x.LkAttachmentTypeId.ToString(), out var attachmentType) ? attachmentType.NameAr : null,
                lkAttachmentTypeEn = attachmentTypeDictionary.TryGetValue(x.LkAttachmentTypeId.ToString(), out var attachmentType2) ? attachmentType2.NameEn : null,
                LkSecretLevelId = x.LkSecretLevelId,
                lkSecretLevelNameAR = secretLevelDictionary.TryGetValue(x.LkSecretLevelId.ToString(), out var secretLevel) ? secretLevel.NameAr : null,
                lkSecretLevelNameEn = secretLevelDictionary.TryGetValue(x.LkSecretLevelId.ToString(), out var secretLevel2) ? secretLevel2.NameEn : null,
                CaseAttachmentType = x.CaseAttachmentType,
                IsAttachmentMain = x.IsAttachmentMain,
                UrlType = x.UrlType,
            }).ToList();

            return Result<GetAdditionalFilesAndReferralNotesResponse>.Success(new GetAdditionalFilesAndReferralNotesResponse
            {
                getAllReferralNotesResponseDTOs = ReferralNotesresult,
                GetAllAdditionAttachmentDTOs = resultattachments,
                AttachmentResponsePagination = _responsePaginationAttachment,
                ReferalResponsePagination = _responsePaginationReferal
            }, _RefferalResourceLocalizer["GetSuccessfully"]);
        }
    }
}