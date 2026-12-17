using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllInProgressCases;
using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using LinqKit;
using System.Linq.Expressions;


namespace _4EPlatform.Application.Helpers
{
    public static class FilterCases
    {
        public static Expression<Func<Case, bool>> BuildCaseFilter(GetAllCasesRequest request)
        {
            Expression<Func<Case, bool>> filter = x => true;

            // Search
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                filter = filter.And(x =>
                    (x.Code != null && EF.Functions.Like(x.Code, $"%{search}%")) ||
                    (x.CaseName != null && EF.Functions.Like(x.CaseName, $"%{search}%")) ||
                    (x.SummaryOfTheLawsuit != null && EF.Functions.Like(x.SummaryOfTheLawsuit, $"%{search}%")) ||
                    (x.TracsactionNumber != null && EF.Functions.Like(x.TracsactionNumber, $"%{search}%")) ||
                    x.CaseStages.Any(s => s.CaseNumber != null && EF.Functions.Like(s.CaseNumber, $"%{search}%")) ||
                    x.CasePersons.Any(cp => cp.Litigant != null && cp.Litigant.Name != null && EF.Functions.Like(cp.Litigant.Name, $"%{search}%")));
            }

            // صفة الديوان
            if (request.IsClaimed.HasValue)
                filter = filter.And(x => x.IsClaimed == request.IsClaimed.Value);

            // حالة القضية (Guid)
            if (request.CaseStatusId.HasValue)
                filter = filter.And(x =>
                    x.CaseStages
                        .Where(s => s.CaseStageStatus == CaseStageStatus.Inprogress)
                        .OrderByDescending(s => s.Index)
                        .Select(s => s.LkCaseStatusId)
                        .FirstOrDefault() == request.CaseStatusId.Value);

            // مرحلة الترافع / التنفيذ
            if (request.LKPleadingStageId.HasValue)
                filter = filter.And(x =>
                    x.CaseStages
                        .Where(s => s.CaseStageStatus == CaseStageStatus.Inprogress)
                        .OrderByDescending(s => s.Index)
                        .Select(s => s.LKPleadingStageId)
                        .FirstOrDefault() == request.LKPleadingStageId.Value);

            // حالة الترافع
            if (request.PleadingStatus.HasValue)
                filter = filter.And(x => x.PleadingStatus == request.PleadingStatus);

            // حالة التنفيذ
            if (request.ExecutionStatus.HasValue)
                filter = filter.And(x => x.ExecutionStatus == request.ExecutionStatus);

            // الحالة النسبية
            if (request.CaseStatus.HasValue)
                filter = filter.And(x => x.CaseStatus == request.CaseStatus);

            // نتيجة القضية
            if (request.caseResult.HasValue)
                filter = filter.And(x => x.CaseStages.Any(a => a.CaseStageSessions.Any(a => a.SessionReport.Any(a => a.CaseResult == request.caseResult))));

            // الدائرة
            if (request.CourtAreaId.HasValue)
                filter = filter.And(x => x.CaseStages.Any(a => a.CourtArea.Id == request.CourtAreaId));

            // فريق القضية
            if (request.UserIds != null && request.UserIds.Any())
                filter = filter.And(x => x.CaseTeamMembers.Any(tm => request.UserIds.Contains(tm.UserId ?? Guid.Empty)));



            // تاريخ الحكم
            if (request.JudgmentDateFrom.HasValue || request.JudgmentDateTo.HasValue)
            {
                filter = filter.And(x => x.CaseStages.Any(s => s.CaseStageSessions.Any(a => a.SessionReport.Any(r => r.SessionResult == SessionResult.Judgment) &&
                        (!request.JudgmentDateFrom.HasValue || s.CreatedOn.Date >= request.JudgmentDateFrom.Value.Date) &&
                        (s.CreatedOn.Date <= (request.JudgmentDateTo ?? DateTime.Now.Date))
                    )));
            }

            // عام الدعوى
            if (request.LawsuitDateFrom.HasValue || request.LawsuitDateTo.HasValue)
            {
                filter = filter.And(x =>
                    x.LawsuitDate.HasValue &&
                    (!request.LawsuitDateFrom.HasValue || x.LawsuitDate.Value >= request.LawsuitDateFrom.Value) &&
                    (x.LawsuitDate.Value <= (request.JudgmentDateTo ?? DateTime.Now.Date))
                );
            }

            // عام الاستئناف
            if (request.AppealDateFrom.HasValue || request.AppealDateTo.HasValue)
            {
                filter = filter.And(x =>
                x.CaseStages.Any(a => a.LKPleadingStage.pleadingData == PleadingData.Appeal &&
                (!request.AppealDateFrom.HasValue || x.CreatedOn >= request.AppealDateFrom.Value) &&
                (x.CreatedOn <= (request.AppealDateTo ?? DateTime.Now))
                ));
            }

            // عام الاعتراض
            if (request.objectionDateFrom.HasValue || request.objectionDateTo.HasValue)
            {
                filter = filter.And(x =>
                x.CaseStages.Any(a => a.LKPleadingStage.pleadingData == PleadingData.High &&
                (!request.AppealDateFrom.HasValue || x.CreatedOn >= request.AppealDateFrom.Value) &&
                (x.CreatedOn <= (request.AppealDateTo ?? DateTime.Now))
                ));
            }

            // مرحلة الترافع 
            if (request.pleadingType != null)
                filter = filter.And(x => x.CaseStages.Any(s => s.LKPleadingStage != null && s.LKPleadingStage.pleadingType == request.pleadingType));
            // حالة الترافع 
            if (request.pleadingData != null)
                filter = filter.And(x => x.CaseStages.Any(s => s.LKPleadingStage != null && s.LKPleadingStage.pleadingData == request.pleadingData));

            // جهة التقاضي
            if (request.LKCaseDirectionId.HasValue)
                filter = filter.And(x => x.LKCourtType.LKCaseDirectionId == request.LKCaseDirectionId);

            // تصنيف الدعوى
            if (request.CategoryId.HasValue)
                filter = filter.And(x => x.CaseCategories.Any(c => c.CategoryId == request.CategoryId));

            return filter;
        }

        public static Expression<Func<Case, bool>> WithCommingFilters(
            this Expression<Func<Case, bool>> filter, GetAllCasesCommingRequest request)
        {

            // المحكمة / اللجنة ناظرة الدعوى
            if (request.LKCourtTypeId.HasValue)
                filter = filter.And(x => x.LKCourtTypeId == request.LKCourtTypeId);
            //تصنيف الدعوى
            if (request.LKLawsuitTypeId.HasValue)
                filter = filter.And(x => x.LKLawsuitTypeId == request.LKLawsuitTypeId);

            return filter;
        }

        public static Expression<Func<Case, bool>> WithInProgressFilters(
            this Expression<Func<Case, bool>> filter, GetAllInProgressCasesRequest request)
        {
            // نوع الدعوة
            if (request.LKLawsuitTypeId.HasValue)
                filter = filter.And(x => x.LKLawsuitTypeId == request.LKLawsuitTypeId);

            // الخصوم
            if (request.LitigantIdId != null && request.LitigantIdId.Any())
                filter = filter.And(x => x.CasePersons.Any(cp => request.LitigantIdId.Contains(cp.Litigant.Id)));

            // المحكمة / اللجنة ناظرة الدعوى
            if (request.LKCourtTypeId.HasValue)
                filter = filter.And(x => x.LKCourtTypeId == request.LKCourtTypeId);

            return filter;
        }

        public static Expression<Func<Case, bool>> WithArchiveFilters(
        this Expression<Func<Case, bool>> filter, GetAllArchiveCasesRequest request)
        {
            // نوع الدعوة
            if (request.LKLawsuitTypeId.HasValue)
                filter = filter.And(x => x.LKLawsuitTypeId == request.LKLawsuitTypeId);

            // الخصوم
            if (request.LitigantIdId != null && request.LitigantIdId.Any())
                filter = filter.And(x => x.CasePersons.Any(cp => request.LitigantIdId.Contains(cp.Litigant.Id)));

            // المحكمة / اللجنة ناظرة الدعوى
            if (request.LKCourtTypeId.HasValue)
                filter = filter.And(x => x.LKCourtTypeId == request.LKCourtTypeId);

            return filter;
        }

        //public static Expression<Func<Case, bool>> BuildCaseFilter(GetAllCasesCommingRequest request)
        //{
        //    Expression<Func<Case, bool>> filter = x => true;

        //    // Search
        //    if (!string.IsNullOrWhiteSpace(request.Search))
        //    {
        //        var search = request.Search.Trim();
        //        filter = filter.And(x =>
        //            (x.Code != null && EF.Functions.Like(x.Code, $"%{search}%")) ||
        //            (x.SummaryOfTheLawsuit != null && EF.Functions.Like(x.SummaryOfTheLawsuit, $"%{search}%")) ||
        //            (x.TracsactionNumber != null && EF.Functions.Like(x.TracsactionNumber, $"%{search}%")));
        //    }

        //    // صفة الديوان
        //    if (request.IsClaimed.HasValue)
        //        filter = filter.And(x => x.IsClaimed == request.IsClaimed.Value);

        //    // حالة القضية (Guid)
        //    if (request.CaseStatusId.HasValue)
        //        filter = filter.And(x =>
        //            x.CaseStages.Any(s => s.CaseStatusId == request.CaseStatusId.Value));

        //    // مرحلة الترافع / التنفيذ
        //    if (request.LKPleadingStageId.HasValue)
        //        filter = filter.And(x =>
        //            x.CaseStages.Any(s => s.LKPleadingStageId == request.LKPleadingStageId));

        //    // حالة الترافع
        //    if (request.PleadingStatus.HasValue)
        //        filter = filter.And(x => x.PleadingStatus == request.PleadingStatus);

        //    // حالة التنفيذ
        //    if (request.ExecutionStatus.HasValue)
        //        filter = filter.And(x => x.ExecutionStatus == request.ExecutionStatus);

        //    // الحالة النسبية
        //    if (request.CaseStatus.HasValue)
        //        filter = filter.And(x => x.CaseStatus == request.CaseStatus);

        //    // فريق القضية
        //    if (request.UserIds != null && request.UserIds.Any())
        //        filter = filter.And(x =>
        //            x.CaseTeamMembers.Any(tm => request.UserIds.Contains(tm.UserId ?? Guid.Empty)));

        //    // تصنيف الدعوى
        //    if (request.CategoryId.HasValue)
        //        filter = filter.And(x =>
        //            x.CaseCategories.Any(c => c.CategoryId == request.CategoryId));

        //    // المحكمة
        //    if (request.LKCourtTypeId.HasValue)
        //        filter = filter.And(x => x.LKCourtTypeId == request.LKCourtTypeId);

        //    // جهة التقاضي
        //    if (request.LKCaseDirectionId.HasValue)
        //        filter = filter.And(x => x.LKCourtType.LKCaseDirectionId == request.LKCaseDirectionId);

        //    //// مختصر منطوق الحكم
        //    //if (!string.IsNullOrWhiteSpace(request.SummaryOfTheLawsuit))
        //    //    filter = filter.And(x =>
        //    //        x.SummaryOfTheLawsuit != null &&
        //    //        EF.Functions.Like(x.SummaryOfTheLawsuit, $"%{request.SummaryOfTheLawsuit}%"));

        //    //// تاريخ قيد الدعوى
        //    //if (request.RegistrationDateFrom.HasValue)
        //    //    filter = filter.And(x => x.CreatedOn.Date >= request.RegistrationDateFrom.Value.Date);
        //    //if (request.RegistrationDateTo.HasValue)
        //    //    filter = filter.And(x => x.CreatedOn.Date <= request.RegistrationDateTo.Value.Date);


        //    //// عام الاعتراض
        //    //if (request.ObjectionDateFrom.HasValue)
        //    //    filter = filter.And(x =>
        //    //        x.CaseStages.Any(s => s.CreatedOn.Date >= request.ObjectionDateFrom.Value.Date));
        //    //if (request.ObjectionDateTo.HasValue)
        //    //    filter = filter.And(x =>
        //    //        x.CaseStages.Any(s => s.CreatedOn.Date <= request.ObjectionDateTo.Value.Date));



        //    //// تاريخ الحكم
        //    //if (request.JudgmentDateFrom.HasValue)
        //    //    filter = filter.And(x =>
        //    //        x.CaseStages.Any(s => s.CreatedOn.Date >= request.JudgmentDateFrom.Value.Date));
        //    //if (request.JudgmentDateTo.HasValue)
        //    //    filter = filter.And(x =>
        //    //        x.CaseStages.Any(s => s.CreatedOn.Date <= request.JudgmentDateTo.Value.Date));

        //    return filter;
        //}
    }
}
