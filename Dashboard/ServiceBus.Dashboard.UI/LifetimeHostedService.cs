
namespace ServiceBus.Dashboard.UI;

public class LifetimeHostedService : IHostedService
{
    private readonly ILogger<LifetimeHostedService> logger;

    public LifetimeHostedService(ILogger<LifetimeHostedService> logger)
    {
        this.logger = logger;
    }
    public Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogWarning("################### StartAsync ###################");
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogWarning("################### StopAsync ###################");
        return Task.CompletedTask;
    }
}
