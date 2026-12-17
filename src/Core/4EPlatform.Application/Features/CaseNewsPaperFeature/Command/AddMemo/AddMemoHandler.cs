using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddMemo.Validator;
using _4EPlatform.Application.IClientGrpc.Defense;
using _4EPlatform.Application.Proto.LegalDefense;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using UploadHelper.Helpers;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;
namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddMemo
{
    /// <summary>
    /// Handler for processing <see cref="AddMemoCommand"/> to create a legal memorandum for a case stage session.
    /// </summary>
    public class AddMemoHandler : IRequestHandler<AddMemoCommand, Result<AddMemoResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IDefenseClient _defenseClient;
        private readonly IWebHostEnvironment _webHost;
        private readonly INotificationClient _notificationClient;
        private readonly ILookupClient _lookupClient;
        private readonly Guid _loggedInUser;
        public AddMemoHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, IDefenseClient defenseClient,
            IHttpContextAccessor httpContext, IWebHostEnvironment webHost, INotificationClient notificationClient, ILookupClient lookupClient)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _defenseClient = defenseClient;
            _webHost = webHost;
            _notificationClient = notificationClient;
            _lookupClient = lookupClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContext);
        }
        /// /// <summary>
        /// Handles creating case memos by validating the request, ensuring the related case and session are valid, then creating and linking memos based on the source type (BOG or Rival), 
        /// registering BOG memos with the external Defense system, optionally adding the current user to the case team, and finally saving all changes and returning the created memo IDs.
        /// </summary>
        /// <returns>Task<Result<AddMemoResponse>></returns>
        /// <exception cref="RpcException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        ///
        public async Task<Result<AddMemoResponse>> Handle(AddMemoCommand request, CancellationToken cancellationToken)
        {
            var ValidateCase = await new AddMemoRequestValidator(_stringLocalizer).ValidateAsync(request.Request, cancellationToken);

            if (!ValidateCase.IsValid)
                return Result.Error(new ErrorList(ValidateCase.Errors.Select(e => e.ErrorMessage).ToList()));

            var CaseEntity = await _unitOfWork.Repository<Case>()
                                              .GetAllAsTracking(x => x.Id == request.Request.CaseId)
                                              .Include(a => a.CaseTeamMembers)
                                              .Include(a => a.CasePersons).ThenInclude(p => p.Litigant)
                                              .FirstOrDefaultAsync(cancellationToken);
            if (CaseEntity is null)
                return Result.NotFound(_stringLocalizer["CaseNotFound"]);

            var CaseStageSessionEntity = await _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>()
                                              .GetAllAsNoTracking(x => x.Id == request.Request.CaseStageSessionId)
                                              .FirstOrDefaultAsync(cancellationToken);


            if (CaseStageSessionEntity is null)
                return Result.NotFound(_stringLocalizer["CaseStageSessionNotFound"]);

            if (CaseStageSessionEntity.SessionReport.Count != 0)
                return Result.NotFound(_stringLocalizer["CannotAddMemo"]);


            //if (CaseStageSessionEntity.DateExchangeMemo < DateTime.Now)
            //    return Result.Unavailable(_stringLocalizer["DateExchangeMemePassed"]);

            var MemosIds = new List<Guid>();

            var LegalStudyTeamMember = CaseEntity.CaseTeamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalStudy && x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main)
                                                                 .FirstOrDefault();

            if (LegalStudyTeamMember is null)
                return Result.NotFound(_stringLocalizer["LegalStudyNotFound"]);

            ;

            string MemoName = request.Request.Name ?? string.Empty;

            if (string.IsNullOrEmpty(MemoName))
            {
                var memoNames = _unitOfWork.Repository<CaseNewsPaper>().GetAllAsNoTracking(x => x.CaseStageSessionId == request.Request.CaseStageSessionId &&
                x.CaseNewsPaperType == request.Request.CaseNewsPaperType && x.SourceType == request.Request.SourceType).IgnoreQueryFilters().ToList();

                if (!memoNames.Any())
                    MemoName = "1";

                else
                {
                    var lastMemoName = memoNames.OrderByDescending(x => x.CreatedOn).FirstOrDefault()?.Name;
                    if (int.TryParse(lastMemoName, out int lastMemoNumber))
                    {
                        MemoName = (lastMemoNumber + 1).ToString();
                    }
                    else
                    {
                        MemoName = "1";
                    }
                }
            }


            if (request.Request.SourceType == SourceType.BOG && request.Request.CaseNewsPaperType == CaseNewsPaperType.ReplyMemo)
            {
                var RivalNewspaper = await _unitOfWork.Repository<CaseNewsPaper>()
                                                  .GetAllAsTracking(x => request.Request.CaseNewspaperIds.Contains(x.Id) && x.SourceType
                                                  != SourceType.BOG && !x.ReplyNewsPaperReplies.Any(a => a.State == State.NotDeleted))
                                                  .ToListAsync();

                if (RivalNewspaper is null || RivalNewspaper.Count == 0)
                    return Result.NotFound(_stringLocalizer["InvalidRivalNewspapers"]);

                if (LegalStudyTeamMember.UserId != _loggedInUser)
                    return Result.Forbidden(_stringLocalizer["UnAuthorizedToAddMemoForBOG"]);

                if (request.Request.ReplyType == ReplyType.FromCurruntMemo)
                {
                    var NewspaperEntity = await _unitOfWork.Repository<CaseNewsPaper>()
                                                           .GetAllAsNoTracking(x => x.Id == request.Request.CurruntMemoId)
                                                           .FirstOrDefaultAsync();
                    if (NewspaperEntity == null)
                        return Result.NotFound(_stringLocalizer["CurrentMemoNotFound"]);

                    foreach (var Newspaper in RivalNewspaper)
                    {

                        var RelatedNewspaper = new NewsPaperReply()
                        {
                            MainCaseNewsPaperId = NewspaperEntity.Id,
                            ReplyCaseNewsPaperId = Newspaper.Id
                        };

                        await _unitOfWork.Repository<NewsPaperReply>().AddAsync(RelatedNewspaper);

                        Newspaper.CaseTeamMemberId = null;
                        await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(Newspaper);
                    }
                }

                if (request.Request.ReplyType == ReplyType.FromSepareatedMemos)
                {
                    var memoNumber = int.TryParse(MemoName, out var num) ? num : 1;
                    foreach (var Newspaper in RivalNewspaper)
                    {

                        var NewspaperEntity = new CaseNewsPaper
                        {
                            CaseId = request.Request.CaseId,
                            CaseStageId = request.Request.CaseStageId,
                            Description = request.Request.NewsPaperTemplateContent,
                            CaseStageSessionId = request.Request.CaseStageSessionId,
                            TemplateId = request.Request.TemplateId,
                            CaseNewsPaperType = request.Request.CaseNewsPaperType,
                            CaseStatus = CaseStatus.UnderStudy,
                            SourceType = SourceType.BOG,
                            Name = memoNumber.ToString(),
                            FieldContained = request.Request.FieldContained,
                            CaseTeamMemberId = LegalStudyTeamMember.Id,
                        };
                        if (request.Request.TemplateId != null)
                            await AddCaseNewsPaperDepartmentHelper.Add(NewspaperEntity, request.Request.CaseNewsPaperDepartments, _webHost);

                        memoNumber = memoNumber + 1;
                        await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(NewspaperEntity);
                        await _unitOfWork.SaveChangesAsync();

                        LegalStudyTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;
                        await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(LegalStudyTeamMember);
                        var RelatedNewspaper = new NewsPaperReply()
                        {
                            MainCaseNewsPaperId = NewspaperEntity.Id,
                            ReplyCaseNewsPaperId = Newspaper.Id
                        };
                        await _unitOfWork.Repository<NewsPaperReply>().AddAsync(RelatedNewspaper);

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

                        MemosIds.Add(NewspaperEntity.Id);

                        Newspaper.CaseTeamMemberId = null;
                        await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(Newspaper);
                    }
                }

                if (request.Request.ReplyType == ReplyType.FromOneReplyMemo)
                {
                    var NewspaperEntity = new CaseNewsPaper
                    {
                        CaseId = request.Request.CaseId,
                        CaseStageId = request.Request.CaseStageId,
                        Description = request.Request.NewsPaperTemplateContent,
                        CaseStageSessionId = request.Request.CaseStageSessionId,
                        TemplateId = request.Request.TemplateId,
                        CaseNewsPaperType = request.Request.CaseNewsPaperType,
                        CaseStatus = CaseStatus.UnderStudy,
                        SourceType = SourceType.BOG,
                        Name = MemoName,
                        FieldContained = request.Request.FieldContained,
                        CaseTeamMemberId = LegalStudyTeamMember.Id,
                    };
                    if (request.Request.TemplateId != null)
                        await AddCaseNewsPaperDepartmentHelper.Add(NewspaperEntity, request.Request.CaseNewsPaperDepartments, _webHost);

                    await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(NewspaperEntity);

                    LegalStudyTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;
                    await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(LegalStudyTeamMember);

                    foreach (var Newspaper in RivalNewspaper)
                    {

                        var RelatedNewspaper = new NewsPaperReply()
                        {
                            MainCaseNewsPaperId = NewspaperEntity.Id,
                            ReplyCaseNewsPaperId = Newspaper.Id
                        };

                        await _unitOfWork.Repository<NewsPaperReply>().AddAsync(RelatedNewspaper);

                        Newspaper.CaseTeamMemberId = null;
                        await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(Newspaper);
                    }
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

                    MemosIds.Add(NewspaperEntity.Id);
                }


                await _unitOfWork.Repository<Case>().UpdateAsync(CaseEntity);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                var ReceiversIds = new List<string>()
                {
                   LegalStudyTeamMember.Id.ToString(),
                };

                foreach (var MemoId in MemosIds)
                {
                    var requestNotification = NotificationHelper.CreateCaseNotification(CaseNotificationType.AddMemo, ReceiversIds, MemoId);
                    await _notificationClient.SendManyNotifications(requestNotification);
                }
                return Result.Success(new AddMemoResponse() { MemosIds = MemosIds }, _stringLocalizer["AddedSuccessfully"]);
            }

            else if (request.Request.SourceType == SourceType.BOG && (request.Request.CaseNewsPaperType == CaseNewsPaperType.SufficiencyMemo || request.Request.CaseNewsPaperType == CaseNewsPaperType.GeneralMemo))
            {
                if (LegalStudyTeamMember.UserId != _loggedInUser)
                    return Result.Forbidden(_stringLocalizer["UnAuthorizedToAddMemoForBOG"]);

                var NewspaperEntity = new CaseNewsPaper
                {
                    CaseId = request.Request.CaseId,
                    CaseStageId = request.Request.CaseStageId,
                    Description = request.Request.NewsPaperTemplateContent,
                    CaseStageSessionId = request.Request.CaseStageSessionId,
                    TemplateId = request.Request.TemplateId,
                    CaseNewsPaperType = request.Request.CaseNewsPaperType,
                    CaseStatus = CaseStatus.UnderStudy,
                    SourceType = SourceType.BOG,
                    Name = MemoName,
                    FieldContained = request.Request.FieldContained,
                    CaseTeamMemberId = LegalStudyTeamMember.Id,
                };
                if (request.Request.TemplateId != null)
                    await AddCaseNewsPaperDepartmentHelper.Add(NewspaperEntity, request.Request.CaseNewsPaperDepartments, _webHost);

                await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(NewspaperEntity);

                LegalStudyTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;
                await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(LegalStudyTeamMember);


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

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                MemosIds.Add(NewspaperEntity.Id);
                var ReceiversIds = new List<string>()
                {
                   LegalStudyTeamMember.Id.ToString(),
                };

                //foreach (var MemoId in MemosIds)
                //{
                //    var requestNotification = NotificationHelper.CreateCaseNotification(CaseNotificationType.AddMemo, ReceiversIds, MemoId);
                //    await _notificationClient.SendManyNotifications(requestNotification);
                //}

                return Result.Success(new AddMemoResponse() { MemosIds = MemosIds }, _stringLocalizer["AddedSuccessfully"]);
            }

            else
            {
                var LegalRepresentorTeamMember = CaseEntity.CaseTeamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalRepresntor && x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main)
                                                                .FirstOrDefault();
                if (LegalRepresentorTeamMember is null)
                    return Result.NotFound(_stringLocalizer["LegalRepresentorNotFound"]);

                if (LegalRepresentorTeamMember.UserId != _loggedInUser)
                    return Result.Forbidden(_stringLocalizer["UnAuthorizedToAddMemoForRival"]);

                var filePath = await Upload.UploadFileSmartAsync(request.Request.RivalAttachment, _webHost, $"Share/{Guid.NewGuid()}ShareAttachments");

                var NewspaperForRival = new CaseNewsPaper
                {
                    CaseId = request.Request.CaseId,
                    CaseStageId = request.Request.CaseStageId,
                    CaseStageSessionId = request.Request.CaseStageSessionId,
                    FilePath = filePath,
                    SourceType = request.Request.SourceType,
                    CaseNewsPaperType = request.Request.CaseNewsPaperType,
                    CaseTeamMemberId = LegalStudyTeamMember.Id,
                    Name = MemoName,
                };
                if (request.Request.TemplateId != null)
                    await AddCaseNewsPaperDepartmentHelper.Add(NewspaperForRival, request.Request.CaseNewsPaperDepartments, _webHost);

                await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(NewspaperForRival);
                await _unitOfWork.SaveChangesAsync();

                LegalStudyTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;
                await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(LegalStudyTeamMember);
                foreach (var NewspaperId in request.Request.CaseNewspaperIds)
                {
                    var RelatedNewspaper = new NewsPaperReply()
                    {
                        MainCaseNewsPaperId = NewspaperForRival.Id,
                        ReplyCaseNewsPaperId = NewspaperId
                    };
                    await _unitOfWork.Repository<NewsPaperReply>().AddAsync(RelatedNewspaper);
                }
                MemosIds.Add(NewspaperForRival.Id);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                if (request.Request.SourceType == SourceType.Rival && request.Request.CaseNewsPaperType == CaseNewsPaperType.ReplyMemo)
                {
                    var CaseStageEntity = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                                              .GetAllAsNoTracking(x => x.Id == request.Request.CaseStageId)
                                              .FirstOrDefaultAsync(cancellationToken);
                    await SendOpponentMemoReceivedNotification(CaseEntity, CaseStageSessionEntity, CaseStageEntity);
                }

                return Result.Success(new AddMemoResponse() { MemosIds = MemosIds }, _stringLocalizer["AddedSuccessfully"]);
            }



        }

        private async Task SendOpponentMemoReceivedNotification(Case caseModel, Domain.Models.SessionModels.CaseStageSession session, Domain.Models.CaseModels.CaseStage? caseStage)
        {
            var oppositeStageType = caseStage != null ? caseStage.IsExecution ? StageTeamMemberType.Pleading : StageTeamMemberType.Execution : StageTeamMemberType.Execution;

            var partiesText = string.Join("\n", caseModel.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
            { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant?.Name}"));

            var receiversList = caseModel.CaseTeamMembers
                .Where(x => (x.TeamMemberType == TeamMemberType.LegalStudy || x.TeamMemberType == TeamMemberType.LegalSecretary || x.TeamMemberType == TeamMemberType.LegalSupervisor)
                && x.UserId.HasValue && x.IsActive && x.StageTeamMemberType != oppositeStageType)
                .Select(x => x.UserId.Value.ToString())
                .Distinct()
                .ToList();

            var DynamicFields = new List<DynamicFields>()
            {
                new DynamicFields()
                {
                    FieldTitle = "رقم القضية",
                    FieldValue = caseModel.Code   ?? "لا يوجد"
                },
                new DynamicFields()
                {
                    FieldTitle = "الاطراف",
                    FieldValue = partiesText   ?? "لا يوجد"
                },
                new DynamicFields()
                {
                    FieldTitle = "ملخص موضوع الدعوى",
                    FieldValue = caseModel.SummaryOfTheLawsuit ?? "لا يوجد"
                },
                new DynamicFields()
                {
                    FieldTitle = "موعد إغلاق تبادل المذكرات",
                    FieldValue = session.DateExchangeMemo?.ToString("dd/MM/yyyy") ?? "لا يوجد"
                },
                new DynamicFields()
                {
                    FieldTitle = "موعد الجلسة القادمة",
                    FieldValue =session.SessionDate.ToString("dd/MM/yyyy") + " " +DateTime.Today.Add(session.SessionTime).ToString("hh:mm tt")   ?? "لا يوجد"
                },
                new DynamicFields()
                {
                    FieldTitle = "تاريخ الحدث",
                    FieldValue = DateTime.Now.ToString("dd/MM/yyyy")   ?? "لا يوجد"
                },
                new DynamicFields()
                {
                    FieldTitle = "وقت الحدث",
                    FieldValue = DateTime.Now.ToString("hh:mm tt")  ?? "لا يوجد"
                }
            };

            var NotificationReq = new NotificationsDTO()
            {
                DynamicFields = DynamicFields,
                Receivers = receiversList,
                ActionType = ActionType.OpponentMemoReceived,
                CaseId = caseModel.Id,
            };

            await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUser);
        }
    }
}
