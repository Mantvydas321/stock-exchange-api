using StockExchange.API.Services;

namespace StockExchange.API.Tasks;

//TODO: Rename
public class MyBackgroundTask : BackgroundService, IDisposable
{
    private readonly ILogger<MyBackgroundTask> _logger;
    private Timer? _timer = null;
    private IServiceProvider _serviceProvider;

    public MyBackgroundTask(ILogger<MyBackgroundTask> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("MyBackgroundTask is starting");
        _timer = new Timer(DoWork, null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(5));
        return Task.CompletedTask;
    }
    
    
    private void DoWork(object? state)
    {
        _logger.LogInformation("MyBackgroundTask is running");
        using var scope = _serviceProvider.CreateScope();
        var fulfilmentService = scope.ServiceProvider.GetRequiredService<IFulfilmentService>();
        fulfilmentService.FindFills();
    }
    
    
    public override void Dispose()
    {
        base.Dispose();
        _timer?.Dispose();
    }
}