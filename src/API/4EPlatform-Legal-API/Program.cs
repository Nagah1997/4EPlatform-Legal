using _4EPlatform.Application.Features.CaseNewspaperFeature.BackgroundJobs;
using _4EPlatform.PermissionsGroupingChecker;
using _4EPlatform_studies_API.GrpClientsConfig;
using Hangfire;
using Hangfire.SqlServer;


var builder = WebApplication.CreateBuilder(args);



//Repositry
builder.Services.AddUnitOfWorkRepository();
//Services
builder.Services.AddDiServices(builder.Configuration);
//GRPC
builder.Services.AddGrpc();
//Kestral
builder.ConfigureKestrel();
//DBContext
builder.Services.DatatBaseContext(builder, builder.Configuration?.GetValue<bool>("IsDevelopment") ?? false);
//Localization
builder.Services.AddLocalizationOptions();
//Logger
builder.Logger(builder);
//Controller
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
// Swagger
builder.Services.Swagger();
//Rate Limit
builder.Services.AddRateLimitings(builder.Configuration);
//Cors
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll", policy =>
//    {
//        policy.AllowAnyOrigin()      // �� Domain
//              .AllowAnyMethod()      // �� Method (GET, POST, etc.)
//              .AllowAnyHeader();     // �� Headers
//    });

//    // �� Policy ���� (���� ������)
//    options.AddPolicy("AllowSpecificOrigin", policy =>
//    {
//        policy.WithOrigins("http://localhost:3000")  // ��� ��� Domains ��������
//              .AllowAnyMethod()
//              .AllowAnyHeader()
//              .AllowCredentials();  // �� ������� Cookies �� Authentication
//    });
//});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowCors", policy =>
        policy.WithOrigins(
                builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                    ?? new[] { "http://localhost:3000" })
            .AllowAnyHeader()
            .AllowAnyMethod());
});
//Version
builder.Services.AddVersioning();
//Authentication
builder.Services.AuthenticationRepo(builder);
// Grpc Clients
builder.Services.AddLegalPermissionClient(builder.Configuration["GrpcServiceSettings:LegalUrl"]);
builder.Services.AddCommonGrpcClients(builder.Configuration["GrpcServiceSettings:CommonUrl"]);
builder.Services.AddUserManagementGrpcClients(builder.Configuration["GrpcServiceSettings:UserManagementUrl"]);
builder.Services.AddCategoryGrpcClients(builder.Configuration["GrpcServiceSettings:Category"] ?? "TransactionUrl Not Found");
builder.Services.AddTransactionGrpcClients(builder.Configuration["GrpcServiceSettings:TransactionUrl"] ?? "TransactionUrl Not Found");
builder.Services.AddOrgHierararchyGrpcClients(builder.Configuration["GrpcServiceSettings:orgUrl"]);
builder.Services.AddDefenseGrpcClients(builder.Configuration["GrpcServiceSettings:DefenceUrl"]);
builder.Services.AddNotificationGrpcClients(builder.Configuration["GrpcServiceSettings:NotificationUrl"]);
builder.Services.DocumentArchiveClient(builder.Configuration["GrpcServiceSettings:DocumentArchiveUrl"]);
builder.Services.AddTemplateGrpcClients(builder.Configuration["GrpcServiceSettings:Templateurl"]);

builder.Services.AddStudyGrpcClients(builder.Configuration["GrpcServiceSettings:StudiesUrl"] ?? "StudiesUrl Not Found");
builder.Services.AddBlogGrpcClients(builder.Configuration["GrpcServiceSettings:JudgementUrl"] ?? "JudgementUrl Not Found");

builder.Services.AddDbContext<AppDBContext>((serviceProvider, options) =>
{
    var logger = serviceProvider.GetRequiredService<ILogger<AuditEntityInterceptor>>();

    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.AddInterceptors(new AuditEntityInterceptor(logger));
});
//builder.Services.AddSingleton<ECorrespondenceConfig>(sp =>
//{
//    // ����� �������� �� appsettings.json ��������
//    var config = builder.Configuration.GetSection("ECorrespondence");
//    return new ECorrespondenceConfig
//    {
//        ServiceUrl = config["ServiceUrl"] ?? throw new Exception("ECorrespondence:ServiceUrl is missing"),
//        Username = config["Username"] ?? throw new Exception("ECorrespondence:Username is missing"),
//        AppUserName = config["AppUserName"] ?? throw new Exception("ECorrespondence:AppUserName is missing"),
//        AppPassword = config["AppPassword"] ?? throw new Exception("ECorrespondence:AppPassword is missing")
//    };
//});

//builder.Services.AddHangfireServices(builder.Configuration);

// ✅ 1) Storage

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddHangfire(config => config
              .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
              .UseSimpleAssemblyNameTypeSerializer()
              .UseRecommendedSerializerSettings()
              .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
              {
                  CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                  SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                  QueuePollInterval = TimeSpan.Zero,
                  UseRecommendedIsolationLevel = true,
                  DisableGlobalLocks = true
              }));
// ✅ 2) Server (مهم جداً)
builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = 5;                          // عدد الـ Workers
    options.Queues = new[] { "default" };             // الـ Queues اللي بيسمع عليها
    options.ServerName = $"MyApp-{Environment.MachineName}";
    options.SchedulePollingInterval = TimeSpan.FromSeconds(15);  // كل 15 ثانية يدور على Jobs مجدولة
});

// ✅ 3) الـ Jobs
builder.Services.AddScoped<ResumptionOfTheRouteJob>();
builder.Services.AddScoped<MemoExchangeReminderJob>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (builder.Configuration?.GetValue<bool>("IsDevelopment") ?? false)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHsts();
app.UseCors("AllowCors");



//}
#region Localization Middleware
var options = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(options.Value);
#endregion
using (var serviceScope = app.Services.CreateScope())
{
    var dbContext = serviceScope.ServiceProvider.GetRequiredService<AppDBContext>();
    var serviceProvider = serviceScope.ServiceProvider;
    if (!serviceScope.ServiceProvider.GetService<AppDBContext>().AllMigrationsApplied())
    {
        serviceScope.ServiceProvider.GetService<AppDBContext>().Migrate();
    }
    ContextSeed.Seed(dbContext, serviceProvider);
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
//app.UseExceptionHandler();
app.UseHangfireDashboard("/hangfire");

app.UseMiddleware<PermissionsGroupingCheckerMiddleware>();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")),
    RequestPath = "/wwwroot",
    OnPrepareResponse = ctx =>
    {
        // ��� CORS Headers
        ctx.Context.Response.Headers.Add("Access-Control-Allow-Origin", "*");
        ctx.Context.Response.Headers.Add("Access-Control-Allow-Methods", "GET, OPTIONS");
        ctx.Context.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Accept");

        // Optional: Cache Control �������
        ctx.Context.Response.Headers.Add("Cache-Control", "public, max-age=3600");
    }
});
app.UseStaticFiles();
app.UseSerilogRequestLogging();
app.AddMapGrpcServicesApp();
app.UseRateLimiter();
app.UseExceptionHandler();
app.MapControllers();

////  تفعيل الـ Hangfire Dashboard
//app.UseHangfireDashboard("/hangfire", new DashboardOptions
//{
//    Authorization = new[] { new HangfireAuthorizationFilter() }
//});//  تسجيل الـ Recurring Job
////RecurringJobsRegistration.RegisterMosheerSyncJob();
//// ✅ جدولة الـ Jobs
//app.UseHangfireJobs();
HangfireExtensions.UseHangfireJobs(app);
app.Run();

