using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Application.Protos.TransactionCaseProto;

namespace _4EPlatform.Application.Services
{
    public class TransactionCaseService(IUnitOfWork _unitOfWork, ITeamMemberRefeeral teamMemberRefeeral, IStringLocalizer<SharedResource> _sharedLocalizer) : TransactionCaseProtoService.TransactionCaseProtoServiceBase
    {
        public override async Task<GetTransactionCaseByIdResponse> GetTransactionCaseById(GetTransactionCaseByIdRequest request, ServerCallContext context)
        {
            var id = Guid.TryParse(request.CaseId, out var caseId) ? caseId : Guid.Empty;

            var entity = _unitOfWork.Repository<Domain.Models.CaseModels.Case>()
                .GetAllAsTracking(x => x.Id == id)
                .FirstOrDefault();
            var stage = entity.CaseStages.FirstOrDefault();
            if (entity == null)
                return null;

            var caseModel = new TransactionCaseProto
            {
                Id = entity.Id.ToString(),
                Attribution = entity.Attribution,
                CaseName = entity.CaseName,
                ExectionDocument = (int)entity.ExecutionStatus,
                JudgmentNumber = stage.JudgmentNumber,
                LkCaseStatusId = stage.LkCaseStatusId.ToString(),
                LkCaseStatusNameAr = stage?.LkCaseStatus?.NameAr,
                LkCaseStatusNameEn = stage?.LkCaseStatus?.NameAr,
                LkSecertLevelId = entity.LKSecertLevelId.ToString(),
                LkPleadingStageId = stage.LKPleadingStageId.ToString(),
                LkPleadingStageNameAr = stage?.LKPleadingStage?.NameAr,
                LkPleadingStageNameEn = stage?.LKPleadingStage?.NameEn,
                Code = entity.Code,
                LawsuitDescription = entity.LawsuitDescription,
                SummaryOfTheLawsuit = entity.SummaryOfTheLawsuit,
                TracsactionNumber = entity.TracsactionNumber,
                TransactionId = entity.TransactionId.ToString(),
            };

            caseModel.ExtraAttachments.AddRange(
                entity.AttachmentCases
                    .Where(a => a.CaseAttachmentType == CaseAttachmentType.Transaction && !a.IsAttachmentMain)
                    .Select(at => new TransactionCaseAttachmentProto
                    {
                        FileName = at.FileName,
                        FileUrl = at.FileUrl,
                        Description = at.Description,
                        LkAttachmentTypeId = at.LkAttachmentTypeId.ToString(),
                        LkSecretLevelId = at.LkSecretLevelId.ToString(),
                        Name = at.Name,
                        Note = at.Note,
                        UrlType = (int)at.UrlType,
                        Id = at.Id.ToString()
                    })
            );
            caseModel.TransactionAttachments.AddRange(
             entity.AttachmentCases
                 .Where(a => a.CaseAttachmentType == CaseAttachmentType.Transaction && a.IsAttachmentMain)
                 .Select(at => new TransactionCaseAttachmentProto
                 {
                     FileName = at.FileName,
                     FileUrl = at.FileUrl,
                     Description = at.Description,
                     LkAttachmentTypeId = at.LkAttachmentTypeId.ToString(),
                     LkSecretLevelId = at.LkSecretLevelId.ToString(),
                     Name = at.Name,
                     Note = at.Note,
                     UrlType = (int)at.UrlType,
                     Id = at.Id.ToString()
                 })
         );



            var response = new GetTransactionCaseByIdResponse();
            response.TransactionCaseProto = caseModel;
            return response;

        }

        public async override Task<GetProcessorsAndConnectionsInCaseResponse> GetProcessorsAndConnectionsInCase(GetProcessorsAndConnectionsInCaseRequest request, ServerCallContext context)
        {
            var referenceIds = request.GetProcessorsAndConnectionsInCaseList
                .Where(x => !string.IsNullOrWhiteSpace(x.ReferenceId))
                .Select(x => Guid.TryParse(x.ReferenceId, out var id) ? id : (Guid?)null)
                .Where(x => x.HasValue)
                .Select(x => x.Value)
                .ToList();

            var transactionIds = request.GetProcessorsAndConnectionsInCaseList
                .Where(x => !string.IsNullOrWhiteSpace(x.TransactionsId))
                .Select(x => Guid.TryParse(x.TransactionsId, out var id) ? id : (Guid?)null)
                .Where(x => x.HasValue)
                .Select(x => x.Value)
                .Distinct()
                .ToList();

            var Cases = _unitOfWork.Repository<Case>()
                .GetAllAsNoTracking(x => referenceIds.Contains(x.Id) || (x.TransactionId != null && transactionIds.Contains(x.TransactionId.Value)))
                .ToList();

            if (!Cases.Any())
            {
                return new GetProcessorsAndConnectionsInCaseResponse
                {
                    IsSuccess = false,
                    Message = _sharedLocalizer["StudyNotFound"]
                };
            }


            var CasesList = new List<GetProcessorsAndConnectionsResponseInCaseList>();

            CasesList.AddRange(Cases.Select(s =>
            {
                var relatedId = request.GetProcessorsAndConnectionsInCaseList
                    .FirstOrDefault(x => x.ReferenceId == s.Id.ToString() ||
                    x.TransactionsId == s.TransactionId?.ToString())?.RelatedId;
                return MapStudyToProto(s, relatedId);
            }));

            var response = new GetProcessorsAndConnectionsInCaseResponse()
            {
                IsSuccess = true,
                GetProcessorsAndConnectionsResponseInCaseList = { CasesList },
                Message = _sharedLocalizer["RetrievedSuccessfully"]

            };
            return response;
        }
        private GetProcessorsAndConnectionsResponseInCaseList MapStudyToProto(Case item, string relatedId = null)
        {

            var lastSessionReport = item.CaseStages
                .OrderBy(x => x.CreatedOn)
                .FirstOrDefault()
                ?.CaseStageSessions
                .OrderByDescending(s => s.SessionDate)
                .FirstOrDefault()
                ?.SessionReport
                .OrderByDescending(r => r.CreatedOn)
                .FirstOrDefault();
            var CaseResult = lastSessionReport?.CaseResult;

            return new GetProcessorsAndConnectionsResponseInCaseList
            {
                RelatedId = relatedId,
                TransactionId = item.TransactionId?.ToString(),
                Id = item.Id.ToString(),
                Code = item.Code,
                TracsactionNumber = item.TracsactionNumber,

                ReferenceId = item.Id.ToString(),

                LawsuitTypeAr = item?.LKLawsuitType?.NameAr ?? null,
                LawsuitTypeEn = item?.LKLawsuitType?.NameEn ?? null,

                CaseStatus = (int?)item.CaseStatus,
                CaseResult = CaseResult != null ? (int?)CaseResult : null,
                OwnerId = item.CaseTeamMembers?.FirstOrDefault(x => x.CaseMemberProgress == CaseMemberProgress.InProgress)?.UserId?.ToString(),

                CreatedOn = item.CreatedOn.ToString(),
                Note = item.LawsuitDescription,
                LawsuitDate = item.LawsuitDate?.ToString("yyyy-MM-ddTHH:mm:ss"),

                Attachments =
                 {
                     item.AttachmentCases.Where(x=>!new[] { CaseAttachmentType.Completed, CaseAttachmentType.FollowUp }.Contains(x.CaseAttachmentType))
                     .Select(a => new ProcessorsAndConnectionsInCaseAttachmentDto
                     {
                         Id = a.Id.ToString(),

                         LKSecretLevelId = a.LkSecretLevelId?.ToString(),

                         LKAttachmentTypeId = a.LkAttachmentTypeId?.ToString(),

                         Note = a.Note,

                         Descreption = a.Description,

                         Path = a.FileUrl,

                         FileName = a.FileName,

                         Name = a.Name,

                         AttachmentType = (int?)a.CaseAttachmentType ?? -1,

                         UrlType = (int?)a.UrlType ?? -1,

                         CreatOn = a.CreatedOn.ToString("yyyy-MM-ddTHH:mm:ss"),

                     })
                 },
                CompletionAttachment = new CompletionAttachment
                {
                    Groups =
                     {
                         item.TransactionAttachmentNotes
                         .Where(n => n.CaseAttachmentType == CaseAttachmentType.Completed)
                             .Select(g => new CompletionAttachmentGroup
                             {
                                 Note = g.Note,
                                 Attachments =
                                 {
                                     g.AttachmentCases
                                         .Where(a => a.CaseAttachmentType == CaseAttachmentType.Completed)
                                         .Select(a => new ProcessorsAndConnectionsInCaseAttachmentDto
                                         {
                                             Id = a.Id.ToString(),
                                             LKSecretLevelId = a.LkSecretLevelId?.ToString(),
                                             LKAttachmentTypeId = a.LkAttachmentTypeId?.ToString(),
                                             Note = a.Note,
                                             Descreption = a.Description,
                                             Path = a.FileUrl,
                                             FileName = a.FileName,
                                             Name = a.Name,
                                             AttachmentType = (int?)a.CaseAttachmentType ?? -1,
                                             UrlType = (int?)a.UrlType ?? -1,
                                             CreatOn = a.CreatedOn.ToString("yyyy-MM-ddTHH:mm:ss"),
                                         })
                                 }
                             })
                     }
                },
                FollowUpAttachment = new FollowUpAttachment
                {
                    FollowUpAttachmentGroup =
                     {
                         item.TransactionAttachmentNotes
                         .Where(n => n.CaseAttachmentType == CaseAttachmentType.FollowUp)
                             .Select(g => new FollowUpAttachmentGroup
                             {
                                 Note = g.Note,
                                 Attachments =
                                 {
                                     g.AttachmentCases
                                         .Where(a => a.CaseAttachmentType == CaseAttachmentType.FollowUp)
                                         .Select(a => new ProcessorsAndConnectionsInCaseAttachmentDto
                                         {
                                             Id = a.Id.ToString(),
                                             LKSecretLevelId = a.LkSecretLevelId?.ToString(),
                                             LKAttachmentTypeId = a.LkAttachmentTypeId?.ToString(),
                                             Note = a.Note,
                                             Descreption = a.Description,
                                             Path = a.FileUrl,
                                             FileName = a.FileName,
                                             Name = a.Name,
                                             AttachmentType = (int?)a.CaseAttachmentType ?? -1,
                                             UrlType = (int?)a.UrlType ?? -1,
                                             CreatOn = a.CreatedOn.ToString("yyyy-MM-ddTHH:mm:ss"),
                                         })
                                 }
                             })
                     }
                }
            };
        }

        public override async Task<AddTransactionRelatedResponse> AddTransactionRelated(AddTransactionRelatedRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.TransactionsId))
                return new AddTransactionRelatedResponse { Success = false, Message = _sharedLocalizer["TransactionIdRequired"] };

            if (!Guid.TryParse(request.TransactionsId, out var transactionId))
                return new AddTransactionRelatedResponse { Success = false, Message = _sharedLocalizer["TransactionIdRequired"] };

            var cases = await _unitOfWork
                .Repository<Domain.Models.CaseModels.Case>()
                .GetAllAsTracking(s => s.TransactionId == transactionId)
                .ToListAsync(context.CancellationToken);

            if (cases.Count == 0)
                return new AddTransactionRelatedResponse { Success = false, Message = _sharedLocalizer["NotFound"] };

            var attachmentType = (Reference)request.Reference == Reference.Completion ? CaseAttachmentType.Completed : CaseAttachmentType.FollowUp;
            var files = request.Files ?? [];


            

            foreach (var caseModel in cases)
            {


                var transactionStudy = new TransactionAttachmentNote
                {
                    Note = request.NoteRefel,
                    CaseAttachmentType = attachmentType,
                    CaseId = caseModel.Id
                };
                await _unitOfWork.Repository<TransactionAttachmentNote>().AddAsync(transactionStudy);
                await _unitOfWork.SaveChangesAsync();

                foreach (var file in files)
                {
                    Guid? lkSecretLevelId = Guid.TryParse(file.LkSecretLevelId, out var secretId) ? secretId : null;
                    Guid? lkAttachmentTypeId = Guid.TryParse(file.LkAttachmentTypeId, out var attachmentTypeId) ? attachmentTypeId : null;

                    caseModel.AttachmentCases.Add(new AttachmentCase
                    {
                        Name = file.Name,
                        FileName = file.FileName,
                        FileUrl = file.Path,
                        LkSecretLevelId = file.IsMain ? null : lkSecretLevelId,
                        LkAttachmentTypeId = file.IsMain ? null : lkAttachmentTypeId,
                        Note = file.Note,
                        Description = file.Descreption,
                        CaseAttachmentType = attachmentType,
                        IsAttachmentMain = file.IsMain,
                        UrlType = UrlType.Transaction,
                        TransactionAttachmentNoteId = transactionStudy.Id,
                    });

                    foreach (var team in caseModel.CaseTeamMembers)
                    {
                        caseModel.CaseReferrals.Add(new CaseReferral
                        {
                            UserId = team.UserId,
                            TeamMemberType = team.TeamMemberType,
                            Note = request.NoteRefel,
                            MemberAction = MemberAction.Passing,
                            FreomTeammemberType = await teamMemberRefeeral.GetRoleForLogiinUser(caseModel.Id)
                        });
                    }

                }
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return new AddTransactionRelatedResponse
            {
                Success = true,
                Message = _sharedLocalizer["AddSuccessfully"]

            };
        }

        public async override Task<GetCasesByIdsResponse> GetCasesByIds(GetCasesByIdsdRequest request, ServerCallContext context)
        {
            List<Guid> caseGuids = request.CaseIds
                         .Where(id => Guid.TryParse(id, out _))
                         .Select(Guid.Parse)
                         .ToList();
            var cases = _unitOfWork.Repository<Domain.Models.CaseModels.Case>()
                .GetAllAsNoTracking(x=> caseGuids.Contains(x.Id))
                .Select(x=> new CaseProtoModel()
                {
                    Id = x.Id.ToString(),
                    CaseName = x.CaseName,
                    Code = x.Code,
                })
                .ToList();


            var response = new GetCasesByIdsResponse();
            response.Cases.AddRange(cases);


            return response;
        }


    }
}
