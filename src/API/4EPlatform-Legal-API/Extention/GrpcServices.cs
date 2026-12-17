using _4EPlatform.Application.Services;
using _4EPlatform.Application.Services.CategoryUsed;
using _4EPlatform.Application.Services.LegalDefense;
using _4EPlatform.Application.Services.LegalPermissionAction;
using _4EPlatform.Application.Services.Masharakat;
using _4EPlatform.Application.Services.TemplateServices;

namespace _4EPlatform_studies_API.Extention
{
    public static class GrpcServices
    {
        public static void AddMapGrpcServicesApp(this WebApplication app)
        {
            //app.MapGrpcService<MeetingService>();
            app.MapGrpcService<ShareService>();
            app.MapGrpcService<LegalDefenseProtoService>();
            app.MapGrpcService<TransactionCaseService>();
            app.MapGrpcService<LegalPermissionAction>();
            app.MapGrpcService<TemplateService>();
            app.MapGrpcService<TaskRealtedCases>();
            app.MapGrpcService<LegalPermission>();
            app.MapGrpcService<CategoryUsedServece>();

        }
    }
}
