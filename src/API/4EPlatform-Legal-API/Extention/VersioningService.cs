using Hangfire.Dashboard;

namespace _4EPlatform_studies_API.Extention
{
    public static class VersioningService
    {
        public static void AddVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning().AddApiExplorer(options =>
            {
                // Add the versioned API explorer, which also adds IApiVersionDescriptionProvider service
                // note: the specified format code will format the version as "'v'major[.minor][-status]"
                options.GroupNameFormat = "'v'VVV";

                // note: this option is only necessary when versioning by url segment. the SubstitutionFormat
                // can also be used to control the format of the API version in route templates
            });
        }
    }

    public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            // ✅ اسمح في Development بس
            // في Production، حط شرط: User مسجل + عنده Role معين
            return httpContext.User.Identity?.IsAuthenticated ?? false;
        }
    }
}
