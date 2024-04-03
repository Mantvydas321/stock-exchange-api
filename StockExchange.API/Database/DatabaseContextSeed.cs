using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.Retry;
using System.ComponentModel.DataAnnotations;

namespace StockExchange.API.Database;

public class DatabaseContextSeed
{
    private readonly DatabaseContext _context;
    private readonly ILogger<DatabaseContextSeed> _logger;

    public DatabaseContextSeed(DatabaseContext context, ILogger<DatabaseContextSeed> logger)
    {
        _context = context;
        _logger = logger;
    }

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var logger = services.GetRequiredService<ILogger<DatabaseContextSeed>>();

        var seeder = new DatabaseContextSeed(context, logger);

        var policy = seeder.RetryPolicy();
        await policy.ExecuteAsync(seeder.TrySeedAsync);

    }

    private async Task TrySeedAsync()
    {
        _logger.LogInformation("Migrating database");
        await _context.Database.MigrateAsync();
        await SeedStocks();
        await SeedUsers();
    }

    private async Task SeedStocks() {

        if (_context.Stocks.Any())
            return;

        _context.Stocks.Add(new StockEntity() { Ticker = "EQNR", Name = "EQUINOR" });
        _context.Stocks.Add(new StockEntity() { Ticker = "GOGL", Name = "GOLDEN OCEAN GROUP" });
        _context.Stocks.Add(new StockEntity() { Ticker = "Tel", Name = "TELENOR" });
        _context.Stocks.Add(new StockEntity() { Ticker = "NHY", Name = "NORSK HYDRO" });
        await _context.SaveChangesAsync();
    }

    private async Task SeedUsers()
    {
        if (_context.Users.Any())
            return;

        _context.Users.Add(new UserEntity() { Id = Guid.Parse("d2cfab4f-d3ea-45db-83ab-ca38f60c18fa"), Name = "Mantvydas", Email = "email@test.com", APIkey = "HBISIgaYSnNZfGOAPXNmPfzIrEhyajMP" });
        _context.Users.Add(new UserEntity() { Id = Guid.Parse("ac51e04a-266a-41a5-bc1a-d01d3cc18358"), Name = "Mantvydas rek", Email = "testemail@test.com", APIkey = "IBxoLOWUNskVeHzKwmQbVNfMkaGKucwz" });
		_context.Users.Add(new UserEntity() { Id = Guid.Parse("4c282fdb-f7a1-4d08-8a4e-88f4c8a162dd"), Name = "Trading Bot", Email = "test@test.com", APIkey = "ZfNbwdbSSgKYtTuGIUrxlOyPWTyMHsTC" });

		await _context.SaveChangesAsync();
    }


    private AsyncRetryPolicy RetryPolicy()
    {
        return Policy.Handle<Exception>().WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: count => TimeSpan.FromSeconds(Math.Pow(2, count)),
            onRetry: OnRetry
        );
    }

    private void OnRetry(Exception exception, TimeSpan timeSpan, int retry, Context ctx)
    {
        _logger.LogWarning(
            exception,
            "Database migration or seeding failed on attempt {Retry} of {RetryCount}, sleeping for {TimeSpan}",
            retry,
            3,
            timeSpan
        );
    }
}
