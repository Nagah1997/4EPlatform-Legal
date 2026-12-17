using _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllArchivepleading;
using _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllCommingpleading;
using _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllInProgresspleading;
using _4EPlatform.Application.Features.pleadingFeatures.Query.ParentClass;
using LinqKit;
using System.Linq.Expressions;


namespace _4EPlatform.Application.Helpers
{
    public static class Filterpleading
    {
        public static Expression<Func<Case, bool>> BuildpleadingFilter(GetAllpleadingRequest request)
        {
            Expression<Func<Case, bool>> filter = x => true;

            // Search
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                filter = filter.And(x =>
                    (x.Code != null && EF.Functions.Like(x.Code, $"%{search}%")) ||
                    (x.SummaryOfTheLawsuit != null && EF.Functions.Like(x.SummaryOfTheLawsuit, $"%{search}%")) ||
                    (x.TracsactionNumber != null && EF.Functions.Like(x.TracsactionNumber, $"%{search}%")));
            }

            // صفة الديوان
            if (request.IsClaimed.HasValue)
                filter = filter.And(x => x.IsClaimed == request.IsClaimed.Value);

            // حالة القضية (Guid)
            if (request.CaseStatusId.HasValue)
                filter = filter.And(x => x.CaseStages.Any(s => s.LkCaseStatusId == request.CaseStatusId.Value));

            // مرحلة الترافع / التنفيذ
            if (request.LKPleadingStageId.HasValue)
                filter = filter.And(x => x.CaseStages.Any(s => s.LKPleadingStageId == request.LKPleadingStageId));

            // حالة الترافع
            if (request.PleadingStatus.HasValue)
                filter = filter.And(x => x.PleadingStatus == request.PleadingStatus);

            // حالة التنفيذ
            if (request.ExecutionStatus.HasValue)
                filter = filter.And(x => x.ExecutionStatus == request.ExecutionStatus);

            // الحالة النسبية
            if (request.CaseStatus.HasValue)
                filter = filter.And(x => x.CaseStatus == request.CaseStatus);

            // فريق القضية
            if (request.UserIds != null && request.UserIds.Any())
                filter = filter.And(x => x.CaseTeamMembers.Any(tm => request.UserIds.Contains(tm.UserId ?? Guid.Empty)));

            // مرحلة الترافع 
            if (request.pleadingType != null)
                filter = filter.And(x => x.CaseStages.Any(s => s.LKPleadingStage != null && s.LKPleadingStage.pleadingType == request.pleadingType));
            // حالة الترافع 
            if (request.PleadingData != null)
                filter = filter.And(x => x.CaseStages.Any(s => s.LKPleadingStage != null && s.LKPleadingStage.pleadingData == request.PleadingData));

            return filter;
        }

        public static Expression<Func<Case, bool>> WithCommingFilters(
            this Expression<Func<Case, bool>> filter, GetAllpleadingCommingRequest request)
        {
            // تصنيف الدعوى
            if (request.CategoryId.HasValue)
                filter = filter.And(x => x.CaseCategories.Any(c => c.CategoryId == request.CategoryId));

            // المحكمة / اللجنة ناظرة الدعوى
            if (request.LKCourtTypeId.HasValue)
                filter = filter.And(x => x.LKCourtTypeId == request.LKCourtTypeId);

            // جهة التقاضي
            if (request.LKCaseDirectionId.HasValue)
                filter = filter.And(x => x.LKCourtType.LKCaseDirectionId == request.LKCaseDirectionId);

            return filter;
        }

        public static Expression<Func<Case, bool>> WithInProgressFilters(
            this Expression<Func<Case, bool>> filter, GetAllInProgresspleadingRequest request)
        {
            // نوع الدعوة
            if (request.LKLawsuitTypeId.HasValue)
                filter = filter.And(x => x.LKLawsuitTypeId == request.LKLawsuitTypeId);

            // الخصوم
            if (request.LitigantIdId != null && request.LitigantIdId.Any())
                filter = filter.And(x => x.CasePersons.Any(cp => request.LitigantIdId.Contains(cp.Litigant.Id)));

            return filter;
        }

        public static Expression<Func<Case, bool>> WithArchiveFilters(
        this Expression<Func<Case, bool>> filter, GetAllArchivepleadingRequest request)
        {
            // نوع الدعوة
            if (request.LKLawsuitTypeId.HasValue)
                filter = filter.And(x => x.LKLawsuitTypeId == request.LKLawsuitTypeId);

            // الخصوم
            if (request.LitigantIdId != null && request.LitigantIdId.Any())
                filter = filter.And(x => x.CasePersons.Any(cp => request.LitigantIdId.Contains(cp.Litigant.Id)));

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

        //    //// عام الدعوى
        //    //if (request.LawsuitDateFrom.HasValue)
        //    //    filter = filter.And(x => x.LawsuitDate.HasValue &&
        //    //        x.LawsuitDate.Value.Date >= request.LawsuitDateFrom.Value.Date);
        //    //if (request.LawsuitDateTo.HasValue)
        //    //    filter = filter.And(x => x.LawsuitDate.HasValue &&
        //    //        x.LawsuitDate.Value.Date <= request.LawsuitDateTo.Value.Date);

        //    //// عام الاعتراض
        //    //if (request.ObjectionDateFrom.HasValue)
        //    //    filter = filter.And(x =>
        //    //        x.CaseStages.Any(s => s.CreatedOn.Date >= request.ObjectionDateFrom.Value.Date));
        //    //if (request.ObjectionDateTo.HasValue)
        //    //    filter = filter.And(x =>
        //    //        x.CaseStages.Any(s => s.CreatedOn.Date <= request.ObjectionDateTo.Value.Date));

        //    //// عام الاستئناف
        //    //if (request.AppealDateFrom.HasValue)
        //    //    filter = filter.And(x =>
        //    //        x.CaseStages.Any(s => s.CreatedOn.Date >= request.AppealDateFrom.Value.Date));
        //    //if (request.AppealDateTo.HasValue)
        //    //    filter = filter.And(x =>
        //    //        x.CaseStages.Any(s => s.CreatedOn.Date <= request.AppealDateTo.Value.Date));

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
