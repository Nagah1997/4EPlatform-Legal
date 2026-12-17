

using _4EPlatform.Application.ClientGrpc.Lookup;
using _4EPlatform.Application.IClientGrpc.Lookup;

namespace _4EPlatform_studies_API.Extention
{
    public static class RepositoryService
    {
        public static void AddUnitOfWorkRepository(this IServiceCollection services)
        {
            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            services.AddScoped(typeof(IGRepository<>), typeof(GRepository<>));
            services.AddScoped<ILookupClient, LookupClient>();
            //services.AddScoped<PermissionsGroupingCheckerMiddleware, PermissionsGroupingCheckerMiddleware>();

        }
    }
}
