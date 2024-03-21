using StockExchange.API.Services;

namespace StockExchange.API.Tasks;

//TODO: Rename
public class MyBackgroundTask : BackgroundService, IDisposable
{
    private readonly ILogger<MyBackgroundTask> _logger;
    private IServiceProvider _serviceProvider;

    public MyBackgroundTask(ILogger<MyBackgroundTask> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("MyBackgroundTask is starting");

        await Task.Delay(TimeSpan.FromSeconds(5));
        
        await Startup();

		using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromSeconds(5));

		while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
		{
            try
            {
				await DoWork();
			} catch (Exception ex)
            {
				_logger.LogError(ex, "Error while running MyBackgroundTask");
			}
		}
    }
    private async Task Startup()
    {
	    _logger.LogInformation("MyBackgroundTask is running");
	    using var scope = _serviceProvider.CreateScope();
	    var fulfilmentService = scope.ServiceProvider.GetRequiredService<IFulfilmentService>();
	    await fulfilmentService.Startup();
    }
    
    private async Task DoWork()
    {
        _logger.LogInformation("MyBackgroundTask is running");
        using var scope = _serviceProvider.CreateScope();
        var fulfilmentService = scope.ServiceProvider.GetRequiredService<IFulfilmentService>();
        await fulfilmentService.FindFills("EQNR");
    }
    
}