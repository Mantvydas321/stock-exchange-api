using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using StockExchange.Integration.Fixtures;
using StockExchange.Integration.Utils;
using System.Net;
using System.Net.Http.Json;

namespace StockExchange.Integration.Tests;

[Collection("WebHost")]
public class OrderTests : IDisposable
{
    private readonly WebHostFixture _webHostFixture;

    private Guid _orderId = Guid.NewGuid();
    private string _apiKey = ApiKeyGenerator.Generate();

    public OrderTests(WebHostFixture webHostFixture)
    {
        _webHostFixture = webHostFixture;
        Seed();
    }

    [Fact]
    public async Task TestListAllOrders()
    {
        // Arrage
        using var http = _webHostFixture.HttpClient(_apiKey);

        // Act
        var orders = await http.GetFromJsonAsync<List<OrderData>>("api/v1/orders/", JsonConfig.jsonSerializerOptions());

        // Assert
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        List<OrderEntity> expectedOrder = context.Orders.ToList();

        List<OrderData>? result = new List<OrderData>();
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

        Assert.NotNull(orders);
        Assert.Equal(result, orders);
    }

    [Fact]
    public async Task TestGetOrder()
    {
        // Arrage
        using var http = _webHostFixture.HttpClient(_apiKey);

        // Act
        var actualOrder = await http.GetFromJsonAsync<OrderData>($"api/v1/orders/{_orderId}", JsonConfig.jsonSerializerOptions());

        // Asser
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        OrderEntity expectedOrder = context.Orders.First(e => e.Id == actualOrder.Id)!;
        Assert.Equal(expectedOrder.Id, actualOrder.Id);
        Assert.Equal(expectedOrder.VolumeRemaining, actualOrder.VolumeRemaining);
        Assert.Equal(expectedOrder.VolumeRequested, actualOrder.VolumeRequested);
        Assert.Equal(expectedOrder.Price, actualOrder.Price);
        Assert.Equal(expectedOrder.Expiration, actualOrder.Expiration);
        Assert.Equal(expectedOrder.Ticker, actualOrder.Ticker);
        Assert.Equal(expectedOrder.CreatedDate, actualOrder.CreatedDate);
        Assert.Equal(expectedOrder.ModifiedDate, actualOrder.ModifiedDate);
        Assert.Equal(expectedOrder.Status, actualOrder.Status);
        Assert.Equal(expectedOrder.OrderType, actualOrder.OrderType);
    }

    [Fact]
    public async Task TestCreateOrder()
    {
        // Arrange
        using var http = _webHostFixture.HttpClient(_apiKey);
        var newOrder = new CreateOrderCommand
        {
            Volume = 10,
            Price = 100,
            Expiration = DateTime.UtcNow.AddDays(7),
            Ticker = "EQNR",
            OrderType = OrderType.Buy
        };

        // Act
        var response = await http.PostAsJsonAsync("/api/v1/orders", newOrder);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var urlPrefix = "/api/v1/orders/";
        var location = response.Headers.Location!.ToString();
        Assert.StartsWith(urlPrefix, location);
        var orderId = Guid.Parse(location.Substring(urlPrefix.Length));

        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        OrderEntity expectedOrder = context.Orders.First(e => e.Id == orderId)!;
        Assert.Equal(newOrder.Volume, expectedOrder.VolumeRequested);
        Assert.Equal(newOrder.Price, expectedOrder.Price);
        Assert.Equal(newOrder.Expiration, expectedOrder.Expiration);
        Assert.Equal(newOrder.Ticker, expectedOrder.Ticker);
        Assert.Equal(newOrder.OrderType, expectedOrder.OrderType);
    }


    [Fact]
    public async Task TestUpdateOrder()
    {
        // Arrange
        using var http = _webHostFixture.HttpClient(_apiKey);

        UpdateOrderCommand command = new UpdateOrderCommand();
        command.OrderId = _orderId;
        command.Volume = 40;
        command.Price = 10;
        command.Expiration = DateTime.UtcNow.AddDays(10);

        // Act
        var response = await http.PutAsJsonAsync($"/api/v1/orders/{_orderId}", command);
        response.EnsureSuccessStatusCode();

        // Assert
        using var scope = _webHostFixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        var order = context.Orders.First(e => e.Id == _orderId);
        Assert.Equal(40, order.VolumeRequested);
        Assert.Equal(10, order.Price);
        Assert.Equal(command.Expiration, order.Expiration);
    }

    [Fact]
    public async Task TestCancelOrder()
    {
        // Arrange
        using var http = _webHostFixture.HttpClient(_apiKey);

        CancelOrderCommand command = new CancelOrderCommand();
        command.Id = _orderId;

        // Act
        var response = await http.PutAsJsonAsync($"/api/v1/orders/{_orderId}/cancel", command);
        response.EnsureSuccessStatusCode();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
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
            Expiration = DateTime.Now + TimeSpan.FromMinutes(5),
            Ticker = "EQNR",
            CreatedDate = DateTime.Now,
            ModifiedDate = DateTime.Now,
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