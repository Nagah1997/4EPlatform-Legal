namespace _4EPlatform.Application.IntegrationAuth
{
    public interface IIntegrationService
    {
        Task<IntegrationResponse?> IntegrateAsync( CancellationToken cancellationToken = default);
    }
}
