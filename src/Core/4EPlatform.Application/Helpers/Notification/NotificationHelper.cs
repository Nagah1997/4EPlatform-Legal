namespace _4EPlatform.Application.Helpers.Notification
{
    public static class NotificationHelper
    {
        public static NotificationsRequest CreateCaseNotification(
            CaseNotificationType type,
            List<string> receivers,
            Guid Id,
            string? SenderId = null)
        {
            var (titleAr, titleEn, messageAr, messageEn, reportTitle) = type switch
            {

                CaseNotificationType.AddProcedure => (
                    NotificationMessages.AddProcedure_TitleAr,
                    NotificationMessages.AddProcedure_TitleEn,
                    NotificationMessages.AddProcedure_MessageAr,
                    NotificationMessages.AddProcedure_MessageEn,
                    NotificationMessages.AddProcedure_ReportTitle
                ),
                CaseNotificationType.AddClaimForPerformance => (
                    NotificationMessages.AddClaimForPerformance_TitleAr,
                    NotificationMessages.AddClaimForPerformance_TitleEn,
                    NotificationMessages.AddClaimForPerformance_MessageAr,
                    NotificationMessages.AddClaimForPerformance_MessageEn,
                    NotificationMessages.AddClaimForPerformance_ReportTitle
                ),
                CaseNotificationType.PreparationOfPetitionNewspaper => (
                    NotificationMessages.PreparationOfPetitionNewspaper_TitleAr,
                    NotificationMessages.PreparationOfPetitionNewspaper_TitleEn,
                    NotificationMessages.PreparationOfPetitionNewspaper_MessageAr,
                    NotificationMessages.PreparationOfPetitionNewspaper_MessageEn,
                    NotificationMessages.PreparationOfPetitionNewspaper_ReportTitle
                ),
                CaseNotificationType.InsertCaseDetails => (
                    NotificationMessages.InsertCaseDetails_TitleAr,
                    NotificationMessages.InsertCaseDetails_TitleEn,
                    NotificationMessages.InsertCaseDetails_MessageAr,
                    NotificationMessages.InsertCaseDetails_MessageEn,
                    NotificationMessages.InsertCaseDetails_ReportTitle
                ),
                CaseNotificationType.ProcessAndCreateTeam => (
                    NotificationMessages.ProcessAndCreateTeam_TitleAr,
                    NotificationMessages.ProcessAndCreateTeam_TitleEn,
                    NotificationMessages.ProcessAndCreateTeam_MessageAr,
                    NotificationMessages.ProcessAndCreateTeam_MessageEn,
                    NotificationMessages.ProcessAndCreateTeam_ReportTitle
                ),
                CaseNotificationType.GetAndUpdatePreviousPleadingTeam => (
                    NotificationMessages.GetAndUpdatePreviousPleadingTeam_TitleAr,
                    NotificationMessages.GetAndUpdatePreviousPleadingTeam_TitleEn,
                    NotificationMessages.GetAndUpdatePreviousPleadingTeam_MessageAr,
                    NotificationMessages.GetAndUpdatePreviousPleadingTeam_MessageEn,
                    NotificationMessages.GetAndUpdatePreviousPleadingTeam_ReportTitle
                ),
                CaseNotificationType.AddNewParticipant => (
                    NotificationMessages.AddNewParticipant_TitleAr,
                    NotificationMessages.AddNewParticipant_TitleEn,
                    NotificationMessages.AddNewParticipant_MessageAr,
                    NotificationMessages.AddNewParticipant_MessageEn,
                    NotificationMessages.AddNewParticipant_ReportTitle
                ),
                CaseNotificationType.ChangeTeamMember => (
                    NotificationMessages.ChangeTeamMember_TitleAr,
                    NotificationMessages.ChangeTeamMember_TitleEn,
                    NotificationMessages.ChangeTeamMember_MessageAr,
                    NotificationMessages.ChangeTeamMember_MessageEn,
                    NotificationMessages.ChangeTeamMember_ReportTitle
                ),
                CaseNotificationType.ActiveTeamMember => (
                    NotificationMessages.ActiveTeamMember_TitleAr,
                    NotificationMessages.ActiveTeamMember_TitleEn,
                    NotificationMessages.ActiveTeamMember_MessageAr,
                    NotificationMessages.ActiveTeamMember_MessageEn,
                    NotificationMessages.ActiveTeamMember_ReportTitle
                ),
                CaseNotificationType.CancelActiveTeamMember => (
                    NotificationMessages.CancelActiveTeamMember_TitleAr,
                    NotificationMessages.CancelActiveTeamMember_TitleEn,
                    NotificationMessages.CancelActiveTeamMember_MessageAr,
                    NotificationMessages.CancelActiveTeamMember_MessageEn,
                    NotificationMessages.CancelActiveTeamMember_ReportTitle
                ),
                CaseNotificationType.UpdateWeightTeamMember => (
                    NotificationMessages.UpdateWeightTeamMember_TitleAr,
                    NotificationMessages.UpdateWeightTeamMember_TitleEn,
                    NotificationMessages.UpdateWeightTeamMember_MessageAr,
                    NotificationMessages.UpdateWeightTeamMember_MessageEn,
                    NotificationMessages.UpdateWeightTeamMember_ReportTitle
                ),
                CaseNotificationType.PassingNewsPaperByStudy => (
                    NotificationMessages.PassingNewsPaperByStudy_TitleAr,
                    NotificationMessages.PassingNewsPaperByStudy_TitleEn,
                    NotificationMessages.PassingNewsPaperByStudy_MessageAr,
                    NotificationMessages.PassingNewsPaperByStudy_MessageEn,
                    NotificationMessages.PassingNewsPaperByStudy_ReportTitle
                ),
                CaseNotificationType.PassingNewsPaperByParticipant => (
                    NotificationMessages.PassingNewsPaperByParticipant_TitleAr,
                    NotificationMessages.PassingNewsPaperByParticipant_TitleEn,
                    NotificationMessages.PassingNewsPaperByParticipant_MessageAr,
                    NotificationMessages.PassingNewsPaperByParticipant_MessageEn,
                    NotificationMessages.PassingNewsPaperByParticipant_ReportTitle
                ),
                CaseNotificationType.PassingNewsPaperByCertified => (
                    NotificationMessages.PassingNewsPaperByCertified_TitleAr,
                    NotificationMessages.PassingNewsPaperByCertified_TitleEn,
                    NotificationMessages.PassingNewsPaperByCertified_MessageAr,
                    NotificationMessages.PassingNewsPaperByCertified_MessageEn,
                    NotificationMessages.PassingNewsPaperByCertified_ReportTitle
                ),
                CaseNotificationType.ReturnNewsPaper => (
                    NotificationMessages.ReturnNewsPaper_TitleAr,
                    NotificationMessages.ReturnNewsPaper_TitleEn,
                    NotificationMessages.ReturnNewsPaper_MessageAr,
                    NotificationMessages.ReturnNewsPaper_MessageEn,
                    NotificationMessages.ReturnNewsPaper_ReportTitle
                ),
                CaseNotificationType.WithdrawNewsPaper => (
                    NotificationMessages.WithdrawNewsPaper_TitleAr,
                    NotificationMessages.WithdrawNewsPaper_TitleEn,
                    NotificationMessages.WithdrawNewsPaper_MessageAr,
                    NotificationMessages.WithdrawNewsPaper_MessageEn,
                    NotificationMessages.WithdrawNewsPaper_ReportTitle
                ),
                CaseNotificationType.RejectClaimed => (
                 NotificationMessages.RejectClaimed_TitleAr,
                    NotificationMessages.RejectClaimed_TitleEn,
                    NotificationMessages.RejectClaimed_MessageAr,
                    NotificationMessages.RejectClaimed_MessageEn,
                    NotificationMessages.RejectClaimed_ReportTitle
                ),
                CaseNotificationType.CreateCourtResponse => (
                 NotificationMessages.CreateCourtResponse_TitleAr,
                    NotificationMessages.CreateCourtResponse_TitleEn,
                    NotificationMessages.CreateCourtResponse_MessageAr,
                    NotificationMessages.CreateCourtResponse_MessageEn,
                    NotificationMessages.CreateCourtResponse_ReportTitle
                ),
                CaseNotificationType.AddReferralFromSupervisorOrlegalSecretry => (
                    NotificationMessages.AddReferralFromSupervisorToStudy_TitleAr,
                    NotificationMessages.AddReferralFromSupervisorToStudy_TitleEn,
                    NotificationMessages.AddReferralFromSupervisorToStudy_MessageAr,
                    NotificationMessages.AddReferralFromSupervisorToStudy_MessageEn,
                    NotificationMessages.AddReferralFromSupervisorToStudy_ReportTitle

                ),
                CaseNotificationType.CommentMention => (
                    NotificationMessages.CommentMention_TitleAr,
                    NotificationMessages.CommentMention_TitleEn,
                    NotificationMessages.CommentMention_MessageAr,
                    NotificationMessages.CommentMention_MessageEn,
                    NotificationMessages.CommentMention_ReportTitle

                ),
                CaseNotificationType.CreatePublicReferralInNewspaper => (
                    NotificationMessages.CreatePublicReferralInNewspaper_TitleAr,
                    NotificationMessages.CreatePublicReferralInNewspaper_TitleEn,
                    NotificationMessages.CreatePublicReferralInNewspaper_MessageAr,
                    NotificationMessages.CreatePublicReferralInNewspaper_MessageEn,
                    NotificationMessages.CreatePublicReferralInNewspaper_ReportTitle

                ),
                CaseNotificationType.CreatePassingReferralInNewspaper => (
                    NotificationMessages.CreatePassingReferralInNewspaper_TitleAr,
                    NotificationMessages.CreatePassingReferralInNewspaper_TitleEn,
                    NotificationMessages.CreatePassingReferralInNewspaper_MessageAr,
                    NotificationMessages.CreatePassingReferralInNewspaper_MessageEn,
                    NotificationMessages.CreatePassingReferralInNewspaper_ReportTitle
                    ),
                CaseNotificationType.AddMemo => (
                   NotificationMessages.AddMemo_TitleAr,
                   NotificationMessages.AddMemo_TitleEn,
                   NotificationMessages.AddMemo_MessageAr,
                   NotificationMessages.AddMemo_MessageEn,
                   NotificationMessages.AddMemo_ReportTitle
               ),
                CaseNotificationType.AddNewspaper => (
                    NotificationMessages.AddNewsPaper_TitleAr,
                    NotificationMessages.AddNewsPaper_TitleEn,
                    NotificationMessages.AddNewsPaper_MessageAr,
                    NotificationMessages.AddNewsPaper_MessageEn,
                    NotificationMessages.AddNewsPaper_ReportTitle
                ),

                _ => (
                    "إشعار جديد",
                    "New Notification",
                    "لديك إشعار جديد",
                    "You have a new notification",
                    ""
                )
            };

            return new NotificationsRequest
            {
                Title = titleAr,
                TitleEn = titleEn,
                MessageAr = messageAr,
                MessageEn = messageEn,
                ReceiversIds = receivers,
                Date = DateTime.Now,
                ReportTitle = reportTitle,
                ActionUrl = "",//GetActionUrl(type, Id),
                SenderId = SenderId
               ,
            };
        }

        private static string GetActionUrl(CaseNotificationType type, Guid Id)
        {
            return type switch
            {
                CaseNotificationType.AddProcedure => $"/legals/cases-list/case-details/{Id}#Execution",
                CaseNotificationType.AddClaimForPerformance => $"/legals/cases-list/case-details/{Id}#Execution",
                CaseNotificationType.PreparationOfPetitionNewspaper => $"/legals/cases-list/case-details/{Id}#Pleading",
                CaseNotificationType.CreateFullCase => $"/legals/cases-list/add-new-processor",
                CaseNotificationType.ProcessAndCreateTeam => $"/legals/cases-list/case-processing/{Id}",
                CaseNotificationType.GetAndUpdatePreviousPleadingTeam => "",
                CaseNotificationType.AddNewParticipant => $"/legals/cases-list/case-details/{Id}#WorkTeam",
                CaseNotificationType.ChangeTeamMember => "$/legals/cases-list/case-details/{Id}#WorkTeam",
                CaseNotificationType.ActiveTeamMember => "$/legals/cases-list/case-details/{Id}#WorkTeam",
                CaseNotificationType.CancelActiveTeamMember => "$/legals/cases-list/case-details/{Id}#WorkTeam",
                CaseNotificationType.UpdateWeightTeamMember => $"/legals/cases-list/case-details/{Id}#WorkTeam",
                CaseNotificationType.PassingNewsPaperByStudy => $"/legals/cases-list/case-details/{Id}",
                CaseNotificationType.PassingNewsPaperByParticipant => $"/legals/cases-list/case-details/{Id}",
                CaseNotificationType.PassingNewsPaperByCertified => $"/legals/cases-list/case-details/{Id}",
                CaseNotificationType.ReturnNewsPaper => $"/legals/cases-list/case-details/{Id}",
                CaseNotificationType.WithdrawNewsPaper => $"/legals/cases-list/case-details/{Id}",
                CaseNotificationType.RejectClaimed => $"/legals/cases-list/case-details/{Id}#Execution",
                CaseNotificationType.CreateCourtResponse => $"/legals/cases-list/case-details/{Id}",
                CaseNotificationType.AddReferralFromSupervisorOrlegalSecretry => $"/legals/cases-list/case-details/{Id}",
                CaseNotificationType.CommentMention => $"/legals/cases-list/case-details/{Id}",
                CaseNotificationType.CreatePublicReferralInNewspaper => $"/legals/cases-list/case-details/{Id}",
                CaseNotificationType.CreatePassingReferralInNewspaper => $"/legals/cases-list/case-details/{Id}",
                _ => ""
            };
        }

        public static string GetActionUrl(ActionType type, Guid? Id, TeamMemberType? memberType)
        {

            //if(type == ActionType.AddNewCase)
            //{

            //    if (memberType!=null && memberType == TeamMemberType.LegalStudy)
            //    {
            //        return $"/legals/cases-list/case-details/{Id}";
            //    }
            //    else
            //    {
            //        return $"/legals/cases-list/case-details/{Id}?source=inprogress";
            //    }
            //}


            return type switch
            {
                ActionType.AddNewCase => $"/legals/cases-list/case-details/{Id}",
                ActionType.AddNewCaseForRepresentative => $"/legals/cases-list/case-details/{Id}",
                ActionType.AddNewCaseForParticipant => $"/legals/cases-list/case-details/{Id}",
                ActionType.TransferPleading => $"/legals/cases-list/case-details/{Id}",
                ActionType.IncomingCase => $"/legals/cases-list/case-processing/{Id}",
                ActionType.ReturnPleading => $"/legals/cases-list/case-details/{Id}",
                ActionType.WithdrawPleading => $"/legals/cases-list/case-details/{Id}",
                ActionType.ApprovePleading => $"/legals/cases-list/case-details/{Id}",
                ActionType.ConfirmPleadingFiling => $"/legals/cases-list/case-details/{Id}",
                ActionType.ConfirmPleadingAcceptance => $"/legals/cases-list/case-details/{Id}",
                ActionType.UpdateSessionTiming => $"/legals/cases-list/case-details/{Id}",
                ActionType.AddSessionReport => $"/legals/cases-list/case-details/{Id}",
                ActionType.AddJudgmentCopy => $"/legals/cases-list/case-details/{Id}",
                ActionType.RecommendClosureReport => $"/legals/cases-list/case-details/{Id}",
                ActionType.AcceptClosureProposal => $"/legals/cases-list/case-details/{Id}",
                ActionType.RejectClosureProposal => $"/legals/cases-list/case-details/{Id}",
                ActionType.TransferFinalReport => $"/legals/cases-list/case-details/{Id}",
                ActionType.ApproveFinalReport => $"/legals/cases-list/case-details/{Id}",
                ActionType.ReturnFinalReport => $"/legals/cases-list/case-details/{Id}",
                ActionType.DeleteDocumentFromCase => $"/legals/cases-list/case-details/{Id}",
                ActionType.ReplaceCaseTeamMember => $"/legals/cases-list/case-details/{Id}",
                ActionType.FormExecutionTeam => $"/legals/cases-list/case-details/{Id}",
                ActionType.StartExecution => $"/legals/cases-list/case-details/{Id}",
                ActionType.ExecutionCompleted => $"/legals/cases-list/case-details/{Id} ",
                ActionType.JudgmentCopyDeadlineReached => $"/legals/cases-list/case-details/{Id}",
                ActionType.OpponentMemoReceived => $"/legals/cases-list/case-details/{Id}",
                ActionType.OpponentObjectionSubmitted => $"/legals/cases-list/case-details/{Id}",
                ActionType.ObjectionPeriodEnded => $"/legals/cases-list/case-details/{Id}",
                ActionType.ResumptionPeriodEnded => $"/legals/cases-list/case-details/{Id}",
                ActionType.OpponentRequestedResumption => $"/legals/cases-list/case-details/{Id}",
                ActionType.MemoExchangeClosingReminder => $"/legals/cases-list/case-details/{Id}",
                ActionType.CaseReferred => $"/shared-cards/transaction/{Id}?tab=InProgressTransactions",
                _ => ""
            };
        }

        public static string GetReportTitle(ActionType type, TeamMemberType? teamMemberType)
        {

            if (type == ActionType.AddNewCase)
            {
                if (teamMemberType != null && teamMemberType == TeamMemberType.LegalStudy)
                {
                    return "للإحاطة بإحالة القضية إليكم وتكليفكم بالدراسة وإعداد الصحائف";
                }
                else if (teamMemberType != null && teamMemberType == TeamMemberType.Legalparticipant)
                {
                    return "لإحاطة بتكليفكم المشاركة في القضية";
                }
                else if (teamMemberType != null && teamMemberType == TeamMemberType.LegalCertified)
                {
                    return "لإحاطة بتكليفكم الاعتماد في القضية.";
                }

                else if (teamMemberType != null && teamMemberType == TeamMemberType.LegalRepresntor)
                {
                    return " للإحاطة بتمثيلكم الديوان في القضية";
                }
            }

            return type switch
            {
                ActionType.TransferPleading => "تمرير الصحيفة / المذكرة",
                ActionType.IncomingCase => "قضية واردة",
                //ActionType.AddNewCase => "إضافة قضية جديدة",
                ActionType.ReturnPleading => "رد الصحيفة / المذكرة",
                ActionType.WithdrawPleading => "سحب الصحيفة / المذكرة",
                ActionType.ApprovePleading => "اعتماد الصحيفة / المذكرة",
                ActionType.ConfirmPleadingFiling => "تأكيد إيداع الصحيفة",
                ActionType.ConfirmPleadingAcceptance => "تأكيد قبول الصحيفة",
                ActionType.UpdateSessionTiming => "تحديث توقيت الجلسة",
                ActionType.AddSessionReport => "إضافة تقرير الجلسة",
                ActionType.AddJudgmentCopy => "إضافة نسخة الحكم",
                ActionType.RecommendClosureReport => "توصية بتقرير الاكتفاء",
                ActionType.AcceptClosureProposal => "قبول اقتراح الاكتفاء",
                ActionType.RejectClosureProposal => "رفض اقتراح الاكتفاء",
                ActionType.TransferFinalReport => "تمرير التقرير الختامي",

                // ============================================================
                // التقرير الختامي
                // ============================================================
                ActionType.ApproveFinalReport => "تم الاعتماد النهائي للتقرير الختامي وإغلاق القضية بنجاح.",
                ActionType.ReturnFinalReport => "أعيد التقرير الختامي لإجراء التعديلات واستيفاء الملاحظات الواردة",

                // ============================================================
                // المستندات والفريق
                // ============================================================
                ActionType.DeleteDocumentFromCase => "تم حذف مرفق من ملف القضية",
                ActionType.ReplaceCaseTeamMember => "تم تعديل فريق العمل",

                // ============================================================
                // التنفيذ
                // ============================================================
                ActionType.FormExecutionTeam => "تم نقل القضية إلى مرحلة التنفيذ وتشكيل فريق العمل",
                ActionType.StartExecution => "تم إعداد صحيفة طلب التنفيذ والبدء في إجراءات التنفيذ",
                ActionType.ExecutionCompleted => "تم تنفيذ السند التنفيذي وإغلاق طلب التنفيذ",

                // ============================================================
                // المواعيد
                // ============================================================
                ActionType.JudgmentCopyDeadlineReached => "حلّ موعد استلام نسخة الحكم",

                // ============================================================
                // مذكرات واعتراضات الخصم
                // ============================================================
                ActionType.OpponentMemoReceived => "قدم الخصم مذكرة في الدعوى",
                ActionType.OpponentObjectionSubmitted => "تقدم الخصم باعتراض على الحكم",
                ActionType.ObjectionPeriodEnded => "انتهت فترة الاعتراض على الحكم",
                ActionType.ResumptionPeriodEnded => "انتهت فترة معاودة السير بعد الشطب",
                ActionType.OpponentRequestedResumption => "تقدم الخصم بطلب معاودة السير في دعوى مشطوبة",
                ActionType.MemoExchangeClosingReminder => "بقي أسبوع على إغلاق تبادل المذكرات",

                // ============================================================
                // إحالة القضية
                // ============================================================
                ActionType.CaseReferred => "تم إنجاز القضية ، وهي محالة إليكم للاعتماد والرد على أصل المعاملة.",

                // ============================================================
                // Default
                // ============================================================
                ActionType.AddNewCaseForParticipant => "إضافة قضية جديدة",
                ActionType.AddNewCaseForRepresentative => "إضافة قضية جديدة",
                _ => ""
            };
        }
    }
}