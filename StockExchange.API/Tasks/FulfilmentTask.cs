using StockExchange.API.Services;

namespace StockExchange.API.Tasks;

public class FulfilmentTask : BackgroundService
{
    private readonly ILogger<FulfilmentTask> _logger;
    private readonly IServiceProvider _serviceProvider;

    public FulfilmentTask(ILogger<FulfilmentTask> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        _logger.LogInformation(" FulfilmentTask is starting");
        
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("FulfilmentTask is running");
                await DoWork();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while running FulfilmentTask");
            }

            _logger.LogInformation("FulfilmentTask is done, waiting for 1 minute");
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }

    private async Task DoWork()
    {
        using var scope = _serviceProvider.CreateScope();
        var stockService = scope.ServiceProvider.GetRequiredService<IStockService>();
        var fulfilmentService = scope.ServiceProvider.GetRequiredService<IFulfilmentService>();
        
        // For each ticker
        foreach (var ticker in await stockService.GetTickers())
        {
            // Find fills until no more fills are found
            while (await fulfilmentService.FindFill(ticker))
            {
            }
        }
        
    }
}