using _4EPlatform.Domain;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Helpers.Notification
{
    public static class NotificationFieldHelper
    {
        public static string GetFieldTitle(NotificationFieldType type, bool withBrackets = true)
        {
            var title = type switch
            {
                // عام
                NotificationFieldType.EventDate => "تاريخ_الحدث",
                NotificationFieldType.EventTime => "وقت_الحدث",

                // كارت الدراسات
                NotificationFieldType.TransactionNumber => "رقم_المعاملة",
                NotificationFieldType.StudyOrTransactionTitle => "عنوان_الدراسة_أو_المعاملة",
                NotificationFieldType.ProcessingLevel => "درجة_المعالجة",
                NotificationFieldType.ReferralNote => "ملاحظة_الإحالة",
                NotificationFieldType.ReferrerName => "اسم_الممرر",
                NotificationFieldType.ReplyNotes => "ملاحظات_الرد",
                NotificationFieldType.OfficeHeadNotes => "ملاحظات_رئيس_المكتب",
                NotificationFieldType.ApproverName => "اسم_المعتمد",

                // كارت المهام
                NotificationFieldType.TaskId => "رقم_المهمة",
                NotificationFieldType.TaskCompletionTime => "وقت_الإنجاز",
                NotificationFieldType.TaskName => "اسم_المهمة",
                NotificationFieldType.TaskCompletedByName => "اسم_المكلف",
                NotificationFieldType.TaskUnassignedFromName => "اسم_الملغي_عنه",

                // كارت الوثائق
                NotificationFieldType.DocumentId => "رقم_الوثيقة",

                // كارت المشاركات
                NotificationFieldType.ShareId => "رقم_المشاركة",
                NotificationFieldType.CaseNumber => "رقم_القضية",
                NotificationFieldType.ParticipationTarget => "الجهة_أو_الشخص_المطلوب_مشاركته",
                NotificationFieldType.ParticipationSubject => "موضوع_المشاركة",
                NotificationFieldType.ConfidentialityLevel => "درجة_السرية",
                NotificationFieldType.RejectionReason => "سبب_الرفض",
                NotificationFieldType.FinalResponseDate => "تاريخ_الرد_النهائي",
                NotificationFieldType.RespondingParticipantName => "اسم_المشارك_الراد",
                NotificationFieldType.CompletionRequestText => "نص_طلب_الاستكمال",
                NotificationFieldType.NewResponseDate => "تاريخ_الرد_الجديد",
                NotificationFieldType.ReactivationReason => "سبب_إعادة_التفعيل",

                // كارت الدفوع القانونية
                NotificationFieldType.PleaId => "رقم_الدفع",
                NotificationFieldType.PleaName => "اسم_الدفع",

                // كارت الأسانيد
                NotificationFieldType.PrecedentId => "رقم_السند",
                NotificationFieldType.PrecedentName => "اسم_السند",

                // كارت الإجازات
                NotificationFieldType.MemberOnLeaveName => "اسم_العضو",
                NotificationFieldType.SubstituteName => "اسم_البديل",
                NotificationFieldType.LeaveStartDate => "تاريخ_بدء_الإجازة",
                NotificationFieldType.LeaveEndDate => "تاريخ_انتهاء_الإجازة",
                NotificationFieldType.ReplacedMemberName => "اسم_العضو_المستبدل",
                NotificationFieldType.JobRole => "الدور_الوظيفي",

                // كارت الطلبات
                NotificationFieldType.ExtensionDaysCount => "عدد_أيام_التمديد",
                NotificationFieldType.StudyId => "رقم_الدراسة",

                // كارت إدارة التقاضي
                NotificationFieldType.NextSessionDate => "موعد_الجلسة_القادمة",
                NotificationFieldType.CaseType => "نوع_القضية",
                NotificationFieldType.TeamMembersWithRoles => "أعضاء_الفريق_بأدوارهم",
                NotificationFieldType.Parties => "الأطراف",
                NotificationFieldType.CaseSubjectSummary => "ملخص_موضوع_الدعوى",
                NotificationFieldType.PleadingOrMemoType => "نوع_الصحيفة_أو_المذكرة",
                NotificationFieldType.ReturnerName => "اسم_الراد",
                NotificationFieldType.WithdrawerName => "اسم_الساحب",
                NotificationFieldType.DepositingRepresentativeName => "اسم_الممثل_المودع",
                NotificationFieldType.SessionNumber => "رقم_الجلسة",
                NotificationFieldType.NewSessionDateTime => "تاريخ_ووقت_الجلسة_الجديد",
                NotificationFieldType.RepresentativeName => "اسم_الممثل",
                NotificationFieldType.SessionReportText => "نص_تقرير_الجلسة",
                NotificationFieldType.JudgmentType => "نوع_الحكم",
                NotificationFieldType.JudgmentSummary => "مختصر_منطوق_الحكم",
                NotificationFieldType.ProposerName => "اسم_مقدم_الاقتراح",
                NotificationFieldType.ReferralText => "نص_الإحالة",
                NotificationFieldType.DocumentName => "اسم_المستند",
                NotificationFieldType.DeletionReason => "سبب_الحذف",
                NotificationFieldType.PreviousMemberName => "اسم_العضو_السابق",
                NotificationFieldType.NewMemberName => "اسم_العضو_الجديد",
                NotificationFieldType.ExecutionTeamNames => "أسماء_فريق_التنفيذ",
                NotificationFieldType.ExecutionRequestNumber => "رقم_طلب_التنفيذ",
                NotificationFieldType.MemoExchangeCloseDate => "موعد_إغلاق_تبادل_المذكرات",
                NotificationFieldType.JudgmentDate => "تاريخ_الحكم",
                NotificationFieldType.StrikeOffDate => "تاريخ_الشطب",

                // كارت إدارة تصنيف الأحكام ونشرها
                NotificationFieldType.CompilationId => "رقم_المدونة",
                NotificationFieldType.CompilationType => "نوع_المدونة",
                NotificationFieldType.SortedJudgmentsCount => "عدد_الأحكام_المفرزة",
                NotificationFieldType.ForwardedJudgmentsCount => "عدد_الأحكام_الممررة",
                NotificationFieldType.SelectedJudgmentsCount => "عدد_الأحكام_المنتقاة",
                NotificationFieldType.JudgmentsCount => "عدد_الأحكام",
                NotificationFieldType.ClassifiedJudgmentsCount => "عدد_الأحكام_المصنفة",
                NotificationFieldType.ReviewedJudgmentsCount => "عدد_الأحكام_المراجعة",
                NotificationFieldType.JudgmentNumber => "رقم_الحكم",
                NotificationFieldType.ChapterName => "اسم_الباب",
                NotificationFieldType.IndexType => "نوع_الفهارس",
                NotificationFieldType.VolumesCount => "عدد_المجلدات",
                NotificationFieldType.PublishMethod => "طريقة_النشر",
                NotificationFieldType.WithdrawalRequestReason => "سبب_طلب_السحب",
                NotificationFieldType.AddedMemberName => "اسم_العضو_المضاف",
                NotificationFieldType.PhaseName => "اسم_المرحلة",
                NotificationFieldType.MentionerName => "اسم_المشير",
                NotificationFieldType.NoteText => "نص_الملاحظة",
                NotificationFieldType.ReturnReason => "سبب_الرد",

                _ => type.ToString()
            };

            return withBrackets ? $"[{title}]" : title;
        }

        public static DynamicFields CreateField(NotificationFieldType type, string? value, bool withBrackets = true)
        {
            return new DynamicFields
            {
                FieldTitle = GetFieldTitle(type, withBrackets),
                FieldValue = value ?? string.Empty
            };
        }
    }
}
