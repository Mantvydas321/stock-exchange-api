using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using StockExchange.Integration.Fixtures;
using StockExchange.Integration.Utils;
using System.Net.Http.Json;

namespace StockExchange.Integration.Tests;

[Collection("WebHost")]
public class StockTests : IDisposable
{
    private readonly WebHostFixture _webHostFixture;

    private readonly string _ticker = "EQNR";
    private readonly Guid _userId = Guid.NewGuid();
    private readonly string _apiKey = ApiKeyGenerator.Generate();

    public StockTests(WebHostFixture webHostFixture)
    {
        _webHostFixture = webHostFixture;
        Seed();
    }

    [Fact]
    public async Task TestStockListData()
    {
        // Arrange 
        using var http = _webHostFixture.HttpClient(_apiKey);

        // Act
        var response = await http.GetFromJsonAsync<List<StockData>>("api/v1/stocks");

        // Assert
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        List<StockEntity> expectedStocks = context.Stocks.Where(e => e.Ticker == _ticker).ToList()!;

        List<StockData> result = new List<StockData>();
        foreach (StockEntity stock in expectedStocks)
        {
            StockData data = new StockData()
            {
                Name = stock.Name,
                Ticker = stock.Ticker,
            };
            result.Add(data);
        }

        Assert.NotNull(response);
        Assert.Equal(result, response);
    }

    [Fact]
    public async Task TestStockData()
    {
        // Arrange 
        using var http = _webHostFixture.HttpClient(_apiKey);

        // Act
        var response = await http.GetFromJsonAsync<StockData>($"api/v1/stocks/{_ticker}", JsonConfig.jsonSerializerOptions());
        // Assert
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        StockEntity expectedStock = context.Stocks.First(e => e.Ticker == response.Ticker)!;
        Assert.Equal(expectedStock.Ticker, response.Ticker);
        Assert.Equal(expectedStock.Name, response.Name);
    }

    [Fact]
    public async Task TestOrderBookData()
    {
        // Arrange 
        using var http = _webHostFixture.HttpClient(_apiKey);

        // Act
        var response = await http.GetFromJsonAsync<List<OrderData>>($"api/v1/stocks/{_ticker}/orders", JsonConfig.jsonSerializerOptions());

        // Assert
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        List<OrderEntity> expectedOrder = context.Orders.Where(e => e.Ticker == _ticker).ToList()!;

        List<OrderData> result = new List<OrderData>();
        foreach (OrderEntity order in expectedOrder)
        {
            OrderData data = new OrderData()
            {
                Id = order.Id,
                VolumeRemaining = order.VolumeRemaining,
                VolumeRequested = order.VolumeRequested,
                Price = order.Price,
                Expiration = order.Expiration,
                Ticker = order.Ticker,
                CreatedDate = order.CreatedDate,
                ModifiedDate = order.ModifiedDate,
                Status = order.Status,
                OrderType = order.OrderType,
            };
            result.Add(data);
        }

        Assert.NotNull(response);
        Assert.Equal(result, response);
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
        context.StockInventory.RemoveRange(context.StockInventory);
        context.Users.RemoveRange(context.Users);
        context.Stocks.RemoveRange(context.Stocks);
        context.SaveChanges();
    }
}