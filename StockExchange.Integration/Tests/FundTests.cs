using System.Net.Http.Json;
using System.Security.Cryptography;
using Azure;
using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using StockExchange.Integration.Fixtures;
using StockExchange.Integration.Utils;

namespace StockExchange.Integration.Tests;

[Collection("WebHost")]
public class FundsTests : IDisposable
{
	private readonly WebHostFixture _webHostFixture;

	private readonly string _apiKey = ApiKeyGenerator.Generate();
	private readonly Guid _userId = Guid.NewGuid();
	
	public FundsTests(WebHostFixture webHostFixture)
	{
		_webHostFixture = webHostFixture;
		Seed();
	}

	[Fact]
	public async Task TestFundData()
	{
		// Arrange 
		using var http = _webHostFixture.HttpClient(_apiKey);

		// Act
		var funds = await http.GetFromJsonAsync<FundData>("api/v1/funds");
		
		// Assert
		Assert.NotNull(funds);
		Assert.Equal(1000m, funds.Balance);
	}


	[Fact]
	public async Task TestFundDeposit()
	{
		// Arrange 
		using var http = _webHostFixture.HttpClient(_apiKey);
		DepositFundsCommand command = new DepositFundsCommand();
		command.Balance = 500m;

		// Act
		var response = await http.PutAsJsonAsync("api/v1/funds/deposit", command);
		response.EnsureSuccessStatusCode();

		// Assert
		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
		UserEntity user = context.Users.First(e => e.APIkey == _apiKey)!;

		Assert.Equal(1500m, user.Balance);
	}

	[Fact]
	public async Task TestFundsWithdraw()
	{
		// Arrange 
		using var http = _webHostFixture.HttpClient(_apiKey);
		WithdrawFundsCommand command = new WithdrawFundsCommand();
		command.Balance = 500m;

		// Act
		var response = await http.PutAsJsonAsync("api/v1/funds/withdraw", command);
		response.EnsureSuccessStatusCode();


		// Assert
		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
		UserEntity user = context.Users.First(e => e.APIkey == _apiKey)!;

		Assert.Equal(500m, user.Balance);
	}

	public void Dispose()
	{
		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
		context.BalanceTransactions.RemoveRange(context.BalanceTransactions);
		context.Users.RemoveRange(context.Users);
		context.SaveChanges();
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
		context.SaveChanges();
	}
}