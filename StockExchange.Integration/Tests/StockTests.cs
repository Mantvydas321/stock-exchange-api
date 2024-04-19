using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using StockExchange.Integration.Fixtures;
using StockExchange.Integration.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Integration.Tests;

[Collection("WebHost")]
public class StockTests : IClassFixture<SeedStockFixture>
{
	private readonly WebHostFixture _webHostFixture;
	private readonly SeedStockFixture _seedStockFixture;

	public StockTests(WebHostFixture webHostFixture, SeedStockFixture seedStockFixture)
	{
		_webHostFixture = webHostFixture;
		_seedStockFixture = seedStockFixture;
	}

	[Fact]
	public async Task TestStockListData()
	{
		// Arrange 
		using var http = _seedStockFixture.HttpClient();

		// Act
		var response = await http.GetFromJsonAsync<List<StockData>>("api/v1/stocks");

		// Assert
		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

		List<StockEntity> expectedStocks = context.Stocks.Where(e => e.Ticker == _seedStockFixture.Ticker).ToList()!;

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
		using var http = _seedStockFixture.HttpClient();

		// Act
		var response = await http.GetFromJsonAsync<StockData>($"api/v1/stocks/{_seedStockFixture.Ticker}", JsonConfig.jsonSerializerOptions());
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
		using var http = _seedStockFixture.HttpClient();

		// Act
		var response = await http.GetFromJsonAsync<List<OrderData>>($"api/v1/stocks/{_seedStockFixture.Ticker}/orders", JsonConfig.jsonSerializerOptions());

		// Assert
		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

		List<OrderEntity> expectedOrder = context.Orders.Where(e => e.Ticker == _seedStockFixture.Ticker).ToList()!;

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
}
