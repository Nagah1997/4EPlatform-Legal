using Microsoft.AspNetCore.Http.Features;

namespace _4EPlatform_studies_API.Extention
{
    public static class ConfigureKestrelService
    {
        public static void ConfigureKestrel(this WebApplicationBuilder services)
        {
            services.WebHost.ConfigureKestrel(options =>
            {
                options.Listen(IPAddress.Any, 7448, o => o.Protocols = HttpProtocols.Http2);

                // ADDED THIS LINE to fix the problem
                options.Listen(IPAddress.Any, 5187, o => o.Protocols = HttpProtocols.Http1);
                options.Limits.MaxRequestBodySize = 500 * 1024 * 1024;

            });
            services.Services.Configure<FormOptions>(o =>
            {
                o.MultipartBodyLengthLimit = 500 * 1024 * 1024;
            });
        }
    }
}
