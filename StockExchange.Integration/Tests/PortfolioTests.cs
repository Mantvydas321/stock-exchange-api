using Microsoft.Extensions.DependencyInjection;
using Polly;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using StockExchange.Integration.Fixtures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Integration.Tests;

[Collection("WebHost")]
public class PortfolioTests : IClassFixture<SeedStockFixture>
{
	private readonly WebHostFixture _webHostFixture;
	private readonly SeedStockFixture _seedPortfolioFixture;

	public PortfolioTests(WebHostFixture webHostFixture, SeedStockFixture seedPortfolioFixture)
	{
		_webHostFixture = webHostFixture;
		_seedPortfolioFixture = seedPortfolioFixture;
		ResetBalance();
	}

	[Fact]
	public async Task TestPortfolioData()
	{
		// Arrange 
		using var http = _seedPortfolioFixture.HttpClient();

		// Act
		var response = await http.GetFromJsonAsync<List<PortfolioData>>("api/v1/portfolio");

		// Assert
		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
		List<StockInventoryEntity> expectedOrder = context.StockInventory.Where(e => e.UserId == _seedPortfolioFixture.UserId).ToList()!;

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
		using var http = _seedPortfolioFixture.HttpClient();
		DepositPortfolioCommand command = new DepositPortfolioCommand();
		command.Ticker = "EQNR";
		command.Count = 100;

		// Act
		var response = await http.PutAsJsonAsync("api/v1/portfolio/deposit", command);

		// Assert
		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
		StockInventoryEntity stockInventory = context.StockInventory.First(e => e.Ticker == _seedPortfolioFixture.Ticker);

		Assert.Equal("EQNR", stockInventory.Ticker);
		Assert.Equal(200, stockInventory.Count);
	}

	[Fact]
	public async Task TestPortfolioWithdraw()
	{
		// Arrange 
		using var http = _seedPortfolioFixture.HttpClient();
		WithdrawPortfolioCommand command = new WithdrawPortfolioCommand();
		command.Ticker = "EQNR";
		command.Count = 50;

		// Act
		var response = await http.PutAsJsonAsync("api/v1/portfolio/withdraw", command);

		// Assert
		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
		StockInventoryEntity stockInventory = context.StockInventory.First(e => e.Ticker == _seedPortfolioFixture.Ticker);

		Assert.Equal("EQNR", stockInventory.Ticker);
		Assert.Equal(50, stockInventory.Count);
	}

	private void ResetBalance()
	{

		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
		StockInventoryEntity stock = context.StockInventory.First(e => e.Ticker == _seedPortfolioFixture.Ticker)!;
		stock.Count = 100;
		context.SaveChanges();
	}
}
