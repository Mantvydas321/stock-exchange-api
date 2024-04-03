using StockExchange.API.Services;

namespace StockExchange.API.Tasks;

public class ExpireTask : BackgroundService
{
    private readonly ILogger<ExpireTask> _logger;
    private readonly IServiceProvider _serviceProvider;

    public ExpireTask(ILogger<ExpireTask> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
        _logger.LogInformation("ExpireTask is starting");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("ExpireTask is running");
                await DoWork();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while running FulfilmentTask");
            }

            _logger.LogInformation("ExpireTask is done, waiting for 30 seconds");
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }

    private async Task DoWork()
    {
        using var scope = _serviceProvider.CreateScope();
        var expireService = scope.ServiceProvider.GetRequiredService<IExpireService>();
        await expireService.FindExpiredOrder();
    }
}