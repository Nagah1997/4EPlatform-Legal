namespace _4EPlatform.Domain
{
    public enum State
    {
        NotDeleted,
        Deleted
    }
    public enum CaseStageStatus
    {

        Pending = 1,
        Inprogress = 2,
        Finished = 3
    }
    public enum CaseAttachmentType
    {
        Normal = 0,
        Transaction = 1,
        Completed = 2,
        FollowUp = 3

    }
    public enum UrlType
    {
        Legal = 0,
        Transaction = 1
    }


    public enum TeamMemberType
    {
        TechnicalOffice = 7,          // المكتب الفني
        SecretaryTechnicalOffice = 9, // سكرتير المكتب الفني
        LegalSupervisor = 10,        // المشرف
        LegalStudy = 11,       // الدارس 
        Legalparticipant = 12,   //   المشارك
        LegalCertified = 13,     //    المعتمد
        LegalRepresntor = 14,    // الممثل
        LegalSecretary = 15     // السكرتير
    }
    public enum MemberAction
    {
        Referral = 1,
        Passing = 2,
        Complete = 3,
        Return = 4,
        Completion = 5,
    }
    public enum AttachmentAction
    {
        Main = 1,
        Complete = 2,
    }
    public enum CaseMemberProgress
    {
        Pending = 1,
        InProgress = 2,
        Finished = 3,
    }
    public enum CaseRelationReference
    {
        Case = 1,
        Transaction = 2,
        Study = 3,
        Task = 4,
    }
    public enum CaseStatus
    {
        Incoming = 1,
        PendingTeamFormation = 2,//قيد تشكيل الفريق 
        UnderStudy = 3, // قيد الدراسة
        UnderPreparation = 4, // قيد الإعداد
        Returned = 5, // مردودة
        UnderReview = 6, // قيد المراجعة
        UnderApproval = 7, // قيد الإعتماد
        ApprovedForDeposit = 8, // إعتماد للإيداع
        AwaitingCourtResponse = 9, // بإنتظار رد المحكمة
        UnderFollowUp = 13, // قيد المتابعة
        AwaitingSessionReport = 14, // بإنتظار تقرير الجلسة
        AwaitingOpponentObjection = 15, // بإنتظار إعتراض الخصم
        StudyingAppealRequest = 16, // دراسة طلب إستئناف
        StudyingObjectionRequest = 17, // دراسة طلب إعتراض
        AwaitingResumptionDeadline = 18, // بإنتظار مهلة معاودة السير
        ProposingResumptionRequest = 19, // إقتراح طلب معاودة سير
        AwaitingFinalReport = 20, // بإنتظار التقرير الختامي
        ReviewingFinalReport = 21, // مراجعة التقرير الختامي
        CertifiedFinalReport = 22, // أعتماد التقرير الختامي
        UnderArchiving = 23, // قيد الأرشفة
        Archived = 24, // مؤرشفة
        AwaitingJudgmentCopy = 25, // بإنتظار نسخة الحكم
        Approved = 26, // إعتماد
        Deposited = 27, // تم الإيداع
        Finshed = 28, // تم الانتهاء من القضية  
        AwaitingRivalAppeal = 29,  // بانتظار استئناف الخصم
        Rejected = 30, // مرفوضة خاص بي الصحيفه
        Accepted = 31, // مقبولة خاص بي الصحيفه
        NewForExecution = 32,  // جديدة للتنفيذ
        PendingTeamFormationExecution = 33  // قيد تنفيذ فريق التنفيذ
    }
    public enum UserCaseStatus
    {
        Incoming = 1,
        InProgress = 2,
        Archived = 3,
        NotMember = 4
    }
    public enum SourceType
    {
        BOG = 1, // الديوان
        Court = 2, // المحكمة
        Rival = 3, // الخصم
        Other = 4 // أخرى
    }


    public enum ReplyType
    {
        FromCurruntMemo = 1,// مذكرة الرد الحالية 
        FromOneReplyMemo = 2, // انشاء مذكرة مجمعة 
        FromSepareatedMemos = 3, // انشاء مذكرات منفصلة للرد
    }
    public enum SessionStatus
    {
        Pending = 1,
        InProgress = 2,
        Finished = 3,

    }
    public enum SessionResult
    {
        Delay = 1, // تأجيل
        Deletion = 2, // شطب
        Judgment = 3, // حكم
    }
    public enum CaseResult
    {
        ForBOG = 1, // لصالح الديوان
        ForRival = 2, // لصالح الخصم
        ForBOGPartially = 3, // لصالح الديوان جزئيا
    }
    public enum JudgmentStatus
    {
        ApprovePreviosJudgment = 1, // الموافقة على الحكم السابق
        NewJudgment = 2, // حكم جديد
        ReturnPleading = 3, // إعادة المرافعة
    }
    public enum SummeryJudgmenType
    {
        Refarral = 1, // إحالة
        Return = 2, // رد
    }
    public enum CasePersonType
    {
        Plaintiff = 1, // مدعي
        Defendant = 2, // مدعى عليه
        Others = 3, // طرف ثالث
    }
    public enum PleadingStatus // حالة المرافعة
    {
        NoAction = 1,
        EnterRequest = 2,    // استكمال الطلب
        SubmitRequest = 3,   // تقديم الطلب
        PlaceConsideration = 4,  // محل النظر
        AwaitingSession = 5,  // بانتظار الجلسة
        InTheSession = 6,  // في الجلسة
        verdictPronounced = 7, // تم النطق بالحكم
        VerdictReceived = 8, //تم استلام الحكم
        finished = 9 // تم الانتهاء من القضية

    }
    public enum pleadingType
    {
        PreparingAPrimarySchoolNewspaper = 1, // إعداد صحيفة ابتدائية
        PreparingAHighLevelNewspaper = 2,// إعداد صحيفة عالية
        SubmittingAPerformanceClaim = 3, // تقديم مطالبة للاداء
        PreparingAnAppealBrief = 4, // إعداد صيحفة إستئناف
        JudicialEnforcement = 5, // تنفيذ قضائي  
        RequestToContestImplementation = 6, // طلب منازعة التنفيذ
        RequestToResume = 7,// طلب معاودة السير
        Petition = 8,//طلب التماس
        ElementaryPetition = 9,//   ابتدائية التماس
        Implement = 10,//   منازعة تنفيذ   
        ElementaryBack = 11,// ابتدائية معادة
        Elementary = 12,// ابتدائية
        High = 13,// عليا
        RequestHigh = 14, // طلب عليا
        Appeal = 15,// إستئناف
        AppealBack = 16,// استئناف معاد
        AppealPetition = 17,//التماس   إستئناف
        RequesToChangetheRuling = 18, //طلب تغيير حكم
        RequestForInterpretationOftheRuling = 19,// طلب تفسير الحكم
        ChangetheRulingAppeal = 20, //إستئناف تغيير حكم  
        InterpretationtheRulingAppeal = 21, // إستئناف تفسير حكم  
        ElementaryChangetheRulingAppeal = 22, // ابتدائية تغيير حكم
        ElementaryInterpretationtheRulingAppeal = 23, // ابتدائية تفسير حكم

    }
    public enum PleadingData
    {
        Request = 1, // طلب   
        Elementary = 2, // ابتدائية
        High = 3, // عالية   
        Appeal = 4, // إستئناف
        Execution = 5, // تنفيذ
    }

    public enum CommentType
    {
        Comment = 1,
        PublicNote = 2,
        PreviosVersion = 3
    }
    public enum CommentPreviosType
    {
        NoAction = 1,
        Returned = 2,
        Passing = 3,
        Manual = 4,
    }
    public enum CaseNewsPaperType
    {
        NewPaper = 1, // صحيفة
        GeneralMemo = 2, // مذكرة عامة
        SufficiencyMemo = 3, // مذكرة اكتفاء
        ReplyMemo = 4, // مذكرة رد
        ExecutionProccessMemo = 6, // مذكرة  اجراء تنفيذ
        ExecutionCourtRelpy = 7, //  رد المحكمة على التنفيذ
        FinalReport = 8, // تقرير ختامي
    }
    public enum ExectionDocument // سند التنفيذ
    {
        Judgment = 1, // حكم
        File = 2 // مستند
    }
    public enum CaseStageType
    {
        Main = 1,
        Sub = 2
    }
    public enum ExecutionStatus // حالة التنفيذ
    {
        NoAction = 1,
        EnterRequest = 2,     // استكمال الطلب
        SubmitRequest = 3,   // تقديم الطلب
        PlaceConsideration = 4,  // محل النظر
        InProgress = 5,      // قيد التنفيذ
        AwaitingSession = 6,  // بانتظار الجلسة
        InTheSession = 7,  // في الجلسة
        verdictPronounced = 8, // تم النطق بالحكم
        finished = 9 // تم الانتهاء من القضية
    }

    public enum HistoryAction
    {
        Passing = 1,
        Returned = 2,
        Post = 3,
        Put = 4,
        Certified = 5,
        Delete = 6,
        UnderReview = 7,              // قيد المراجعة
        UnderApproval = 8,            // قيد الإعتماد
        Completion = 9,                 // الاستكمال
        Withdraw = 10,
        ClaimPerformance = 11,         // مطالبة بالأداء
        CourtReplay = 12,


        //AI
        SmartClassification = 13,  // تصنيف ذكي                           => /classify/v4
        SmartKeyphrasesSuggestion = 14, // اقتراح ذكي للكلمات المفتاحية => /keyphrases/v4
        SmartReview = 15,          // مراجعة ذكية                        => /smart-review/v2
        SmartBreif = 16,          //                                     => /smart-brief/v2
        SmartStatementOfClaim = 17,       // صحيفة دعوى                        => /pleading/v2/statement-of-claim
        SmartReplyMemorandum = 18,        // مذكرة رد                         => /pleading/v2/reply-memorandum/from-files
        SmartAppealObjection = 19,        // صحيفة اعتراض                      => /pleading/v2/appeal-objection/from-files
        SmartSufficiencyMemorandum = 20,  // مذكرة تمسك واكتفاء               => /pleading/v2/sufficiency-memorandum/from-files

    }

    public enum TeamMemberChangeType
    {
        Main = 1,
        Change = 2,
        Replace = 3
    }
    public enum StageTeamMemberType
    {
        All = 1,
        Pleading = 2,
        Execution = 3
    }

    public enum ClassificationsType
    {
        StudyArchive = 1,
        DocumentArchive = 2,
        DefenseArchive = 3,
        Legal = 4
    }

    public enum OrgType
    {
        Study = 1,
        Shared = 2,
        ArchivedDocument = 3,
        Project = 4,
        Task = 5,
        Notification = 6,
        Transaction = 7,
        Legal = 8,
        Pleading = 9, // الترافع
        Execution = 10, // التنفيذ
    }
    public enum DefaultUserType
    {
        Study = 1,
        Shared = 2,
        ArchivedDocument = 3,
        PreviousStudy = 4,
        Legal = 5,

    }

    public enum LegalTablesFilter
    {
        Case = 1,
        All = 5

    }

    public enum LkCaseStatusType
    {
        Requset = 1,
        Perspective = 2,  // منظورة
        ConvictedInIt = 3,
        ObjectionPeriod = 4,
        CrossedOut = 5,
        Finsihed = 6,
        FinsihedByCrossed = 7
    }
    public enum RegulatoryDurationType
    {
        ObjectionPeriod = 1, // فترة الاعتراض
        ExchangeOfNotes = 2, // تبادل المذكرات
        session = 3,// جلسة  
        ReceivingRuling = 4, // استلام الحكم
        ResumptionOfTheRoute = 5, // معاودة السير
        PerformanceClaim = 6  // مطالبة بالاداء
    }
    public enum ReferenceDefense
    {
        General = 1,
        ArchiveDocumnt = 2,
        Legal = 3,
    }
    public enum CaseNotificationType
    {
        AddProcedure,
        AddClaimForPerformance,
        PreparationOfPetitionNewspaper,
        InsertCaseDetails,
        ProcessAndCreateTeam,
        GetAndUpdatePreviousPleadingTeam,
        AddNewParticipant,
        ChangeTeamMember,
        ActiveTeamMember,
        CancelActiveTeamMember,
        UpdateWeightTeamMember,
        PassingNewsPaperByStudy,
        PassingNewsPaperByParticipant,
        PassingNewsPaperByCertified,
        ReturnNewsPaper,
        WithdrawNewsPaper,
        RejectClaimed,
        CreateCourtResponse,
        AddReferralFromSupervisorOrlegalSecretry,
        CommentMention,
        CreatePublicReferralInNewspaper,
        CreatePassingReferralInNewspaper,
        AddMemo,
        AddNewspaper,
        CreateFullCase
    }
    public enum Status
    {
        // Success Codes
        Success = 200,
        ProcessedSuccess = 0,
        EmailSended = 11,

        // Client Error Codes (4xx)
        BadRequest = 400,
        NotFound = 404,
        InvalidUserInput = 422,
        Unauthorized = 401,
        Forbidden = 403
    }
    public enum Reference
    {
        Study = 1,
        Task = 2,
        Case = 3,
        Completion = 4,
        FollowUp = 5,

    }
    public enum FieldsType
    {
        Text = 1,
        TextArea = 2,
        DropDown = 3,
        CheckBox = 4,
        RadioButton = 5,
        Date = 6,
        File = 7,
        Image = 8
    }

    public enum ActionType
    {
        // كارت الدراسات
        IncomingStudy = 1,                     // دراسة واردة
        AddNewStudy = 2,                       // إضافة دراسة جديدة
        TransferStudy = 3,                     // تمرير الدراسة
        ReplyStudy = 4,                        // رد الدراسة
        CompleteStudy = 5,                     // استكمال الدراسة
        ApproveStudy = 6,                      // اعتماد الدراسة
        ApproveExternalStudyOpinion = 7,       // إعتماد الرأي (للدراسة الخارجية)
        TransactionFollowUp = 8,               // التعقيب على المعاملة
        ApprovedStudyNotice = 9,               // دراسة معتمدة

        // كارت المهام
        AddNewTask = 10,                       // إضافة مهمة جديدة
        ReturnTaskForEdit = 11,                // رد المهمة للتعديل
        CompleteAndForwardTask = 12,           // إنهاء وإحالة المهمة
        UnassignTask = 13,                     // إلغاء إسناد المهمة

        // كارت الوثائق
        ReturnDocumentForCorrection = 14,      // رد الوثيقة للتصحيح

        // كارت المشاركات
        NewShareRequest = 15,                  // طلب مشاركة جديد
        AcceptShareRequest = 16,               // قبول طلب المشاركة
        RejectShareRequest = 17,               // رفض طلب المشاركة
        ReminderToSubmitStatement = 18,        // تذكير بتقديم الإفادة
        SubmitStatementAndReply = 19,          // تقديم الإفادة والرد
        RequestStatementCompletion = 20,       // طلب استكمال الإفادة
        UpdateFinalResponseDeadline = 21,      // تحديث مهلة الرد النهائي
        ReactivateParticipation = 22,          // إعادة تفعيل المشاركة

        // كارت الدفوع القانونية
        NewPlea = 23,                          // دفع جديد
        ReturnPleaForEdit = 24,                // رد الدفع للتعديل
        RejectPlea = 25,                       // رفض الدفع

        // كارت الأسانيد
        NewPrecedent = 26,                     // سند جديد
        ReturnPrecedentForEdit = 27,           // رد السند للتعديل
        RejectPrecedent = 28,                  // رفض السند

        // كارت الإجازات
        RegisterMemberLeave = 29,              // إجازة مستخدم
        AssignedAsSubstitute = 30,             // تم تعيينك كبديل

        // كارت الطلبات
        RequestExtension = 31,                 // طلب تمديد
        AcceptExtensionRequest = 32,           // قبول طلب التمديد
        RejectExtensionRequest = 33,           // رفض طلب التمديد

        // كارت إدارة التقاضي
        IncomingCase = 34,                     // قضية واردة
        AddNewCase = 35,                       // إضافة قضية جديدة
        TransferPleading = 36,                 // تمرير الصحيفة / المذكرة
        ReturnPleading = 37,                   // رد الصحيفة / المذكرة
        WithdrawPleading = 38,                 // سحب الصحيفة / المذكرة
        ApprovePleading = 39,                  // اعتماد الصحيفة / المذكرة
        ConfirmPleadingFiling = 40,            // تأكيد إيداع الصحيفة
        ConfirmPleadingAcceptance = 41,        // تأكيد قبول الصحيفة
        UpdateSessionTiming = 42,              // تحديث توقيت الجلسة
        AddSessionReport = 43,                 // إضافة تقرير الجلسة
        AddJudgmentCopy = 44,                  // إضافة نسخة الحكم
        RecommendClosureReport = 45,           // توصية بتقرير الاكتفاء
        AcceptClosureProposal = 46,            // قبول اقتراح الاكتفاء
        RejectClosureProposal = 47,            // رفض اقتراح الاكتفاء
        TransferFinalReport = 48,              // تمرير التقرير الختامي
        ApproveFinalReport = 49,               // اعتماد التقرير الختامي
        ReturnFinalReport = 50,                // رد التقرير الختامي
        DeleteDocumentFromCase = 51,           // حذف مستند من القضية
        ReplaceCaseTeamMember = 52,            // استبدال عضو في الفريق
        FormExecutionTeam = 53,                // تشكيل فريق التنفيذ
        StartExecution = 54,                   // بدء التنفيذ
        ExecutionCompleted = 55,               // تم التنفيذ
        JudgmentCopyDeadlineReached = 56,      // حلول موعد استلام نسخة الحكم
        OpponentMemoReceived = 57,             // ورود مذكرة من الخصم
        OpponentObjectionSubmitted = 58,       // تقديم اعتراض من الخصم
        ObjectionPeriodEnded = 59,             // انتهاء فترة الاعتراض
        ResumptionPeriodEnded = 60,            // انتهاء مدة معاودة السير
        OpponentRequestedResumption = 61,      // طلب الخصم معاودة السير
        MemoExchangeClosingReminder = 62,      // تذكير بقرب إغلاق تبادل المذكرات
        CaseReferred = 63,                     // قضية محالة
        // تقسيم إشعار إضافة قضية جديدة حسب الدور
        AddNewCaseForParticipant = 88,         // إضافة قضية جديدة (للمشارك/المعتمد)
        AddNewCaseForRepresentative = 89,       // إضافة قضية جديدة (للممثل)

        // كارت إدارة تصنيف الأحكام ونشرها
        AddNewCompilation = 64,                // إضافة مدونة جديدة
        ApproveSorting = 65,                   // اعتماد الفرز
        StartSelectionPhase = 66,              // بدئ مرحلة للانتقاء
        ApproveSelection = 67,                 // اعتماد الانتقاء
        StartClassificationPhase = 68,         // بدئ مرحلة التصنيف والمعالجة
        ApproveClassification = 69,            // اعتماد التصنيف
        StartReviewPhase = 70,                 // بدئ مرحلة للمراجعة
        ApproveReview = 71,                    // اعتماد المراجعة
        ReturnJudgmentForEdit = 72,            // رد الحكم للتعديل
        ApproveArrangement = 73,               // اعتماد الترتيب
        StartIndexingPhase = 74,               // بدئ مرحلة إعداد الفهارس
        GenerateIndexes = 75,                  // توليد الفهارس
        ApproveIndexes = 76,                   // اعتماد الفهارس
        StartProductionPhase = 77,             // بدئ مرحلة للإخراج
        ApproveProduction = 78,                // اعتماد الإخراج
        StartPublishingPhase = 79,             // بدئ مرحلة النشر
        PublishCompilation = 80,               // نشر المدونة
        RequestJudgmentWithdrawal = 81,        // طلب سحب حكم منشور
        WithdrawJudgment = 82,                 // سحب الحكم
        AddCompilationMember = 83,             // إضافة عضو للفريق
        ReplaceCompilationMember = 84,         // استبدال عضو في الفريق
        MentionedInNote = 85,                  // تلقيت إشارة في ملاحظة
        ReturnWholeCompilation = 86,           // إعادة كامل المدونة
        DeleteCompilation = 87                 // حذف المدونة
    }
    public enum CardType
    {
        Studies = 1,           // [كارت_الدراسات]
        Shares = 2,            // [كارت_المشاركات]
        ArchiveDocument = 3,   // [كارت_الوثائق]
        Tasks = 4,             // [كارت_المهام]
        Pleas = 5,             // [كارت_الدفوع]
        Precedents = 6,        // [كارت_الأسانيد]
        Leaves = 7,            // [كارت_الإجازات]
        Requests = 8,          // [كارت_الطلبات]
        Litigation = 9,        // [كارت_إدارة_التقاضي]
        JudgmentsClassification = 10 // [كارت_إدارة_تصنيف_الأحكام_ونشرها]
    }

    public enum RoleType
    {
        study,
        supervisor,
        reresentor,
        sharer

    }

    public enum NotificationType
    {
        SingleDynamic,
        ListDynamic,
        Many
    }

    public enum NotificationFieldType
    {
        // عام
        EventDate = 1,                         // تاريخ الحدث
        EventTime = 2,                         // وقت الحدث

        // كارت الدراسات
        TransactionNumber = 3,                 // رقم المعاملة
        StudyOrTransactionTitle = 4,           // عنوان الدراسة أو المعاملة
        ProcessingLevel = 5,                   // درجة المعالجة
        ReferralNote = 6,                      // ملاحظة الإحالة
        ReferrerName = 7,                      // اسم الممرر
        ReplyNotes = 8,                        // ملاحظات الرد
        OfficeHeadNotes = 9,                   // ملاحظات رئيس المكتب
        ApproverName = 10,                     // اسم المعتمد

        // كارت المهام
        TaskId = 11,                           // رقم المهمة
        TaskCompletionTime = 12,               // وقت الإنجاز
        TaskName = 13,                         // اسم المهمة
        TaskCompletedByName = 14,              // اسم المكلف
        TaskUnassignedFromName = 15,           // اسم الملغي عنه

        // كارت الوثائق
        DocumentId = 16,                       // رقم الوثيقة

        // كارت المشاركات
        ShareId = 17,                          // رقم المشاركة
        CaseNumber = 18,                       // رقم القضية
        ParticipationTarget = 19,              // الجهة أو الشخص المطلوب مشاركته
        ParticipationSubject = 20,             // موضوع المشاركة
        ConfidentialityLevel = 21,             // درجة السرية
        RejectionReason = 22,                  // سبب الرفض
        FinalResponseDate = 23,                // تاريخ الرد النهائي
        RespondingParticipantName = 24,        // اسم المشارك الراد
        CompletionRequestText = 25,            // نص طلب الاستكمال
        NewResponseDate = 26,                  // تاريخ الرد الجديد
        ReactivationReason = 27,               // سبب إعادة التفعيل

        // كارت الدفوع القانونية
        PleaId = 28,                           // رقم الدفع
        PleaName = 29,                         // اسم الدفع

        // كارت الأسانيد
        PrecedentId = 30,                      // رقم السند
        PrecedentName = 31,                    // اسم السند

        // كارت الإجازات
        MemberOnLeaveName = 32,                // اسم العضو
        SubstituteName = 33,                   // اسم البديل
        LeaveStartDate = 34,                   // تاريخ بدء الإجازة
        LeaveEndDate = 35,                     // تاريخ انتهاء الإجازة
        ReplacedMemberName = 36,               // اسم العضو المستبدل
        JobRole = 37,                          // الدور الوظيفي

        // كارت الطلبات
        ExtensionDaysCount = 38,               // عدد أيام التمديد
        StudyId = 39,                          // رقم الدراسة

        // كارت إدارة التقاضي
        NextSessionDate = 40,                  // موعد الجلسة القادمة
        CaseType = 41,                         // نوع القضية
        TeamMembersWithRoles = 42,             // أعضاء الفريق بأدوارهم
        Parties = 43,                          // الأطراف
        CaseSubjectSummary = 44,               // ملخص موضوع الدعوى
        PleadingOrMemoType = 45,               // نوع الصحيفة أو المذكرة
        ReturnerName = 46,                     // اسم الراد
        WithdrawerName = 47,                   // اسم الساحب
        DepositingRepresentativeName = 48,     // اسم الممثل المودع
        SessionNumber = 49,                    // رقم الجلسة
        NewSessionDateTime = 50,               // تاريخ ووقت الجلسة الجديد
        RepresentativeName = 51,               // اسم الممثل
        SessionReportText = 52,                // نص تقرير الجلسة
        JudgmentType = 53,                     // نوع الحكم
        JudgmentSummary = 54,                  // مختصر منطوق الحكم
        ProposerName = 55,                     // اسم مقدم الاقتراح
        ReferralText = 56,                     // نص الإحالة
        DocumentName = 57,                     // اسم المستند
        DeletionReason = 58,                   // سبب الحذف
        PreviousMemberName = 59,               // اسم العضو السابق
        NewMemberName = 60,                    // اسم العضو الجديد
        ExecutionTeamNames = 61,               // أسماء فريق التنفيذ
        ExecutionRequestNumber = 62,           // رقم طلب التنفيذ
        MemoExchangeCloseDate = 63,            // موعد إغلاق تبادل المذكرات
        JudgmentDate = 64,                     // تاريخ الحكم
        StrikeOffDate = 65,                    // تاريخ الشطب

        // كارت إدارة تصنيف الأحكام ونشرها
        CompilationId = 66,                    // رقم المدونة
        CompilationType = 67,                  // نوع المدونة
        SortedJudgmentsCount = 68,             // عدد الأحكام المفرزة
        ForwardedJudgmentsCount = 69,          // عدد الأحكام الممررة
        SelectedJudgmentsCount = 70,           // عدد الأحكام المنتقاة
        JudgmentsCount = 71,                   // عدد الأحكام
        ClassifiedJudgmentsCount = 72,         // عدد الأحكام المصنفة
        ReviewedJudgmentsCount = 73,           // عدد الأحكام المراجعة
        JudgmentNumber = 74,                   // رقم الحكم
        ChapterName = 75,                      // اسم الباب
        IndexType = 76,                        // نوع الفهارس
        VolumesCount = 77,                     // عدد المجلدات
        PublishMethod = 78,                    // طريقة النشر
        WithdrawalRequestReason = 79,          // سبب طلب السحب
        AddedMemberName = 80,                  // اسم العضو المضاف
        PhaseName = 81,                        // اسم المرحلة
        MentionerName = 82,                    // اسم المشير
        NoteText = 83,                         // نص الملاحظة
        ReturnReason = 84                      // سبب الرد
    }
}
