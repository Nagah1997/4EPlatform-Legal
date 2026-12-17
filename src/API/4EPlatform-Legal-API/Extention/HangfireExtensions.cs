using _4EPlatform.Application.Features.CaseNewspaperFeature.BackgroundJobs;
using Hangfire;

namespace _4EPlatform_studies_API.Extention
{

    public static class HangfireExtensions
    {


        // ✅ 2) الجدولة (بعد Build)
        public static IApplicationBuilder UseHangfireJobs(this IApplicationBuilder app)
        {

            RecurringJob.AddOrUpdate<MemoExchangeReminderJob>(recurringJobId: "memo-exchange-reminder",
                                                              methodCall: x => x.ExecuteAsync(),
                                                              cronExpression: "0 0 * * *",
                                                              options: new RecurringJobOptions
                                                              {
                                                                  TimeZone = TimeZoneInfo.FindSystemTimeZoneById(
                                                                      "Egypt Standard Time")
                                                              });


            RecurringJob.AddOrUpdate<ResumptionOfTheRouteJob>(recurringJobId: "ScanResumptionDurations",
                                                              methodCall: x => x.ScanAndScheduleEndingDurations(CancellationToken.None),
                                                              cronExpression: "0 2 * * *",
                                                                options: new RecurringJobOptions
                                                                {
                                                                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById(
                                                                        "Egypt Standard Time")
                                                                });
            return app;
        }
    }
}

