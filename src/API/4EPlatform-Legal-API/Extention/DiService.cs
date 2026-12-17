using _4EPlatform.Application.ClientGrpc.Category;
using _4EPlatform.Application.ClientGrpc.Defense;
using _4EPlatform.Application.ClientGrpc.Document;
using _4EPlatform.Application.ClientGrpc.Lookup;
using _4EPlatform.Application.ClientGrpc.NotificationClient;
using _4EPlatform.Application.ClientGrpc.Transaction;
using _4EPlatform.Application.ClientGrpc.User;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddFinalReport;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByCaseId;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByNewsPaperIds;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByCaseId;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByNewsPaperIds;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetRepresentiveCaseSageByCaseId;
using _4EPlatform.Application.Features.CaseStageFeaure.Query.Validation;
using _4EPlatform.Application.Features.pleadingFeatures.Query.GetPetitionStages;
using _4EPlatform.Application.Features.pleadingFeatures.Query.Validation;
using _4EPlatform.Application.Features.SessionReportFeature.Query.GetAllAttachementBySessionReportId;
using _4EPlatform.Application.Features.SessionReportFeature.Query.GetSessionReportById;
using _4EPlatform.Application.Features.SessionReportFeature.Query.Validation;
using _4EPlatform.Application.Helpers.HtmlToPdf;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Application.IClientGrpc.Category;
using _4EPlatform.Application.IClientGrpc.Defense;
using _4EPlatform.Application.IClientGrpc.Document;
using _4EPlatform.Application.IClientGrpc.Lookup;
using _4EPlatform.Application.IClientGrpc.NotificationClient;
using _4EPlatform.Application.IClientGrpc.TemplateClient;
using _4EPlatform.Application.IClientGrpc.Transaction;
using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Application.Ingration.AI.Helper;
using _4EPlatform.Application.IntegrationAuth;
using _4EPlatform.Application.Mapping.CaseMapping;
using _4EPlatform.Infrastructure.ClientGrpc.Template;
using _4EPlatform.PermissionsGroupingChecker;
using FluentValidation;
using Hangfire;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace _4EPlatform_studies_API.Extention
{
    public static class DiService
    {
        public static void AddDiServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(ApplicationLayer).Assembly);
            });

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddAutoMapper(typeof(ApplicationLayer).Assembly);

            // Singleton + AsyncLocal (الطريقة الرسمية)

            services.AddSingleton<ITokenService, TokenService>();
            services.AddScoped<INotificationClient, NotificationClient>();
            services.AddScoped<NotificationSender>();
            services.AddSingleton<NotificationQueue>();
            services.AddHostedService<NotificationBackgroundService>();
            services.AddScoped<IUserClient, UserClient>();
            services.AddHttpContextAccessor();
            services.AddScoped<ILookupClient, LookupClient>();
            services.AddScoped<ITransactionClient, TransactionClient>();
            services.AddScoped<IOpeningKeyClient, OpeningKeyClient>();
            services.AddScoped<IStudyCategoryClient, StudyCategoryClient>();
            services.AddScoped<ILoginUserValidation, LoginUserValidation>();
            services.AddScoped<IDefenseClient, DefenseClient>();
            services.AddScoped<IDocumentClient, DocumentClient>();
            services.AddScoped<ICaseMappingDto, CaseMappingDto>();
            services.AddScoped<IValidateUserLevelSecret, ValidateUserLevelSecret>();

            services.AddScoped<IValidator<GetRepresentiveCaseSageByParentCaseStageIdRequest>, GetRepresentiveCaseSageByCaseIdValidator>();
            services.AddScoped<IValidator<GetSessionReportByIdRequest>, GetSessionReportByIdRequestValidator>();
            services.AddScoped<IValidator<GetAllAttachementBySessionReportIdRequest>, GetAllAttachementBySessionReportIdRequestValidator>();
            services.AddScoped<IValidator<GetCaseStageByCaseIdRequest>, GetCaseStageByCaseIdRequestValidator>();
            services.AddScoped<IValidator<GetCaseStageByNewsPaperIdsRequest>, GetCaseStageByNewsPaperIdsRequestValidator>();
            services.AddScoped<IValidator<GetAllJudgementFileByCaseIdRequest>, GetAllJudgementFileByCaseIdRequestValidator>();
            services.AddScoped<IValidator<GetFinalReportsByCaseIdRequest>, GetFinalReportsByCaseIdRequestValidator>();
            services.AddScoped<IValidator<GetFinalReportsByNewsPaperIdsRequest>, GetFinalReportsByNewsPaperIdsRequestValidator>();
            services.AddScoped<IValidator<AddFinalReportRequest>, AddFinalReportRequestValidator>();
            services.AddScoped<IValidator<GetPetitionStagesQuery>, GetPetitionStagesValidation>();

            // Exception handler
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();
            services.AddScoped<INotificationClient, NotificationClient>();
            services.AddScoped<NotificationSender>();
            services.AddSingleton<NotificationQueue>();
            services.AddHostedService<NotificationBackgroundService>();
            services.AddScoped<IUserClient, UserClient>();
            services.AddHttpContextAccessor();

            // ================================
            // Notifications (Decorator + Hangfire)
            // ================================
            // الـ Implementation الحقيقي
            //services.AddScoped<NotificationClient>();

            //// الـ Decorator اللي بيعمل Enqueue (ده اللي الـ Handlers بتستخدمه)
            //services.AddScoped<INotificationClient>(sp =>
            //    new NotificationClientHangfireDecorator(
            //        sp.GetRequiredService<NotificationClient>(),
            //        sp.GetRequiredService<IHttpContextAccessor>(),
            //        sp.GetRequiredService<IBackgroundJobClient>(),
            //  sp.GetRequiredService<ILogger<NotificationClientHangfireDecorator>>()));


            // In-process HTML-to-PDF (shared headless Chrome instance)
            services.AddSingleton<PuppeteerBrowserService>();
            services.AddScoped<IPdfHelper, PdfHelper>();

            services.AddScoped<ITemplateClient, TemplateClient>();
            services.AddScoped<ITeamMemberRefeeral, TeamMemberRefeeral>();
            services.AddScoped<PermissionsGroupingCheckerMiddleware>();

            // HttpClient للـ AI Backend (بيسجل IAiBackendClient بنفسه)
            services.AddHttpClient<IAiBackendClient, AiBackendClient>((sp, client) =>
            {
                var settings = sp.GetRequiredService<IConfiguration>()
                                 .GetSection(BCoreSmartSettings.SectionName)
                                 .Get<BCoreSmartSettings>() ?? new BCoreSmartSettings();

                if (!string.IsNullOrWhiteSpace(settings.BaseUrl))
                    client.BaseAddress = new Uri(settings.BaseUrl);

                client.Timeout = Timeout.InfiniteTimeSpan;
            });

            services.Configure<IntegrationOptions>(configuration.GetSection("IntegrationAuth"));
            services.AddHttpClient<IIntegrationService, IntegrationService>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<IntegrationOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
            });
        }
    }
}