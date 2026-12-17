using _4EPlatform.Application.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace _4EPlatform.Application.ClientGrpc.NotificationClient
{
    /// <summary>
    /// Sends queued notifications in the background so requests don't wait on the user/notification services.
    /// </summary>
    public class NotificationBackgroundService(
        NotificationQueue _queue,
        IServiceScopeFactory _scopeFactory,
        ILogger<NotificationBackgroundService> _logger) : BackgroundService
    {
        protected override async System.Threading.Tasks.Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var item in _queue.ReadAllAsync(stoppingToken))
            {
                BackgroundAuthContext.Token = item.AuthorizationToken;
                BackgroundAuthContext.AcceptLanguage = item.AcceptLanguage;
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var sender = scope.ServiceProvider.GetRequiredService<NotificationSender>();

                    if (item.IsBatch)
                        await sender.SendList(item.Requests, item.SenderId);
                    else
                        await sender.Send(item.Requests.First(), item.SenderId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while sending notification");
                }
                finally
                {
                    BackgroundAuthContext.Token = null;
                    BackgroundAuthContext.AcceptLanguage = null;
                }
            }
        }
    }
}
