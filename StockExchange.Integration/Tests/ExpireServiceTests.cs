using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using StockExchange.API.Services;
using StockExchange.Integration.Fixtures;
using StockExchange.Integration.Utils;

namespace StockExchange.Integration.Tests;

[Collection("WebHost")]
public class ExpireServiceTests : IDisposable
{
    private readonly WebHostFixture _webHostFixture;

    private Guid _orderId = Guid.NewGuid();
    private string _apiKey = ApiKeyGenerator.Generate();
    
    public ExpireServiceTests(WebHostFixture webHostFixture)
    {
        _webHostFixture = webHostFixture;
        Seed();
    }

    [Fact]
    public async Task TestExpireOrders()
    {
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var expireService = scope.ServiceProvider.GetRequiredService<IExpireService>();

        await expireService.FindExpiredOrder();

        var order = context.Orders.First(o => o.Id == _orderId);
        Assert.Equal(OrderStatus.Expired, order.Status);
    }

    private void Seed()
    {
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var user = new UserEntity()
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "example@example.com",
            Balance = 1000,
            APIkey = _apiKey
        };
        context.Users.Add(user);
        var stock = new StockEntity()
        {
            Name = "Equinor",
            Ticker = "EQNR"
        };
        context.Stocks.Add(stock);
        var order = new OrderEntity()
        {
            Id = _orderId,
            VolumeRequested = 10,
            VolumeRemaining = 10,
            Price = 1,
            Expiration = DateTime.UtcNow - TimeSpan.FromHours(1),
            Ticker = "EQNR",
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            Status = OrderStatus.Active,
            OrderType = OrderType.Buy,
            UserId = user.Id,
        };
        context.Orders.Add(order);
        context.SaveChanges();
    }

    public void Dispose()
    {
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        context.Orders.RemoveRange(context.Orders);
        context.Users.RemoveRange(context.Users);
        context.Stocks.RemoveRange(context.Stocks);
        context.SaveChanges();
    }
}