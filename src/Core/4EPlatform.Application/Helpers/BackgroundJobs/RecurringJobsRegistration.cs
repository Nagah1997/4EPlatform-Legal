using Hangfire;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.BackgroundJobs
{
    public static class RecurringJobsRegistration
    {
        public static void RegisterMosheerSyncJob()
        {
            RecurringJob.AddOrUpdate<MemoExchangeReminderJob>(
                recurringJobId: "memo-exchnage-daily-sync",
                methodCall: job => job.ExecuteAsync(),
                cronExpression: "0 0 * * *",
                options: new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time")
                });
            // اختياري: نشغّلها مرة أول ما التطبيق يشتغل
            // BackgroundJob.Enqueue<MosheerSyncJob>(job => job.ExecuteAsync());
        }

        public static void RegisterResumptionOfTheRouteJob()
        {
            RecurringJob.AddOrUpdate<ResumptionOfTheRouteJob>(
                recurringJobId: "resumption-of-the-route-daily",
                methodCall: job => job.ScanAndScheduleEndingDurations(CancellationToken.None),
                cronExpression: "0 2 * * *",
                options: new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById(
                        "Egypt Standard Time")
                });
        }

        //public static void RegisterMosheerSyncJob()
        //{
        //    RecurringJob.AddOrUpdate<MosheerSyncJob>(
        //        recurringJobId: "mosheer-daily-sync",
        //        methodCall: job => job.ExecuteAsync(),
        //        // ⚠️ للاختبار: كل 5 دقايق
        //        cronExpression: "*/7 * * * *",
        //        // ⚠️ للإنتاج: كل يوم 11 مساءً
        //        // cronExpression: "0 23 * * *",
        //        options: new RecurringJobOptions
        //        {
        //            TimeZone = TimeZoneInfo.Local
        //        });
        //}
    }

}
