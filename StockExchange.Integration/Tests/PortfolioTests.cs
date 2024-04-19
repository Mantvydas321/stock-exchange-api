using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using StockExchange.Integration.Fixtures;
using StockExchange.Integration.Utils;

namespace StockExchange.Integration.Tests;

[Collection("WebHost")]
public class PortfolioTests : IDisposable
{
    private readonly WebHostFixture _webHostFixture;

    private readonly string _ticker = "EQNR";
    private readonly Guid _userId = Guid.NewGuid();
    private readonly string _apiKey = ApiKeyGenerator.Generate();

    public PortfolioTests(WebHostFixture webHostFixture)
    {
        _webHostFixture = webHostFixture;
        Seed();
    }

    [Fact]
    public async Task TestPortfolioData()
    {
        // Arrange 
        using var http = _webHostFixture.HttpClient(_apiKey);

        // Act
        var response = await http.GetFromJsonAsync<List<PortfolioData>>("api/v1/portfolio");

        // Assert
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        List<StockInventoryEntity> expectedOrder = context.StockInventory.Where(e => e.UserId == _userId).ToList()!;

        List<PortfolioData> result = new List<PortfolioData>();
        foreach (StockInventoryEntity stockInventory in expectedOrder)
        {
            PortfolioData data = new PortfolioData()
            {
                Ticker = stockInventory.Ticker,
                Count = stockInventory.Count,
            };
            result.Add(data);
        }

        Assert.NotNull(response);
        Assert.Equal(result, response);
    }

    [Fact]
    public async Task TestPortfolioDeposit()
    {
        // Arrange 
        using var http = _webHostFixture.HttpClient(_apiKey);
        DepositPortfolioCommand command = new DepositPortfolioCommand();
        command.Ticker = "EQNR";
        command.Count = 100;

        // Act
        var response = await http.PutAsJsonAsync("api/v1/portfolio/deposit", command);
        response.EnsureSuccessStatusCode();

        // Assert
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        StockInventoryEntity stockInventory = context.StockInventory.First(e => e.Ticker == _ticker);

        Assert.Equal("EQNR", stockInventory.Ticker);
        Assert.Equal(200, stockInventory.Count);
    }

    [Fact]
    public async Task TestPortfolioWithdraw()
    {
        // Arrange 
        using var http = _webHostFixture.HttpClient(_apiKey);
        WithdrawPortfolioCommand command = new WithdrawPortfolioCommand();
        command.Ticker = "EQNR";
        command.Count = 50;

        // Act
        var response = await http.PutAsJsonAsync("api/v1/portfolio/withdraw", command);
        response.EnsureSuccessStatusCode();

        // Assert
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        StockInventoryEntity stockInventory = context.StockInventory.First(e => e.Ticker == _ticker);

        Assert.Equal("EQNR", stockInventory.Ticker);
        Assert.Equal(50, stockInventory.Count);
    }

    private void Seed()
    {
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var user = new UserEntity()
        {
            Id = _userId,
            Name = "Test User",
            Email = "example@example.com",
            Balance = 1000,
            APIkey = _apiKey
        };
        context.Users.Add(user);
        var stock = new StockEntity()
        {
            Ticker = _ticker,
            Name = "Equinor"
        };
        context.Stocks.Add(stock);
        var stockInventory = new StockInventoryEntity()
        {
            Count = 100,
            Ticker = _ticker,
            UserId = _userId,
        };
        context.StockInventory.Add(stockInventory);
        context.SaveChanges();
    }

    public void Dispose()
    {
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        context.StockTransactions.RemoveRange(context.StockTransactions);
        context.StockInventory.RemoveRange(context.StockInventory);
        context.Users.RemoveRange(context.Users);
        context.Stocks.RemoveRange(context.Stocks);
        context.SaveChanges();
        
        var ss = context.Stocks.Select(e => e.Ticker).ToList();
        ss = ss;

    }
}