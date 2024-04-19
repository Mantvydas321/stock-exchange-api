using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using StockExchange.Integration.Fixtures;
using StockExchange.Integration.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Integration.Tests;



[Collection("WebHost")]
public class OrderTests : IClassFixture<SeedOrderFixture>
{
	private readonly WebHostFixture _webHostFixture;
	private readonly SeedOrderFixture _seedOrder;

	public OrderTests(WebHostFixture webHostFixture, SeedOrderFixture seedOrder)
	{
		_webHostFixture = webHostFixture;
		_seedOrder = seedOrder;
	}

	[Fact]
	public async Task TestListAllOrders()
	{
		// Arrage
		using var http = _seedOrder.HttpClient();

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
		using var http = _seedOrder.HttpClient();

		// Act
		var actualOrder = await http.GetFromJsonAsync<OrderData>($"api/v1/orders/{_seedOrder.OrderId}", JsonConfig.jsonSerializerOptions());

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
		using var http = _seedOrder.HttpClient();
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
		using var http = _seedOrder.HttpClient();

		UpdateOrderCommand command = new UpdateOrderCommand();
		command.OrderId = _seedOrder.OrderId;
		command.Volume = 40;
		command.Price = 10;
		command.Expiration = DateTime.UtcNow.AddDays(10);

		// Act
		var response = await http.PutAsJsonAsync($"/api/v1/orders/{_seedOrder.OrderId}", command);
		response.EnsureSuccessStatusCode();

		// Assert
		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

		var order = context.Orders.First(e => e.Id == _seedOrder.OrderId);
		Assert.Equal(40, order.VolumeRequested);
		Assert.Equal(10, order.Price);
		Assert.Equal(command.Expiration, order.Expiration);
	}

	[Fact]
	public async Task TestCancelOrder()
	{

		// Arrange
		using var http = _seedOrder.HttpClient();

		CancelOrderCommand command = new CancelOrderCommand();
		command.Id = _seedOrder.OrderId;

		// Act
		var response = await http.PutAsJsonAsync($"/api/v1/orders/{_seedOrder.OrderId}/cancel", command);
		response.EnsureSuccessStatusCode();

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}
}