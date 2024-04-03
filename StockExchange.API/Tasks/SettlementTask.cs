using StockExchange.API.Services;

namespace StockExchange.API.Tasks;

public class SettlementTask : BackgroundService
{
    private readonly ILogger<SettlementTask> _logger;
    private readonly IServiceProvider _serviceProvider;

    public SettlementTask(ILogger<SettlementTask> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        _logger.LogInformation(" SettlementTask is starting");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("SettlementTask is running");
                await DoWork();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while running FulfilmentTask");
            }

            _logger.LogInformation("SettlementTask is done, waiting for 1 minute");
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }

    private async Task DoWork()
    {
        using var scope = _serviceProvider.CreateScope();
        var settlementService = scope.ServiceProvider.GetRequiredService<ISettlementService>();

        //Find settlements until no more settlements are found
        while (await settlementService.FindSettlement())
        {
        }
    }
}