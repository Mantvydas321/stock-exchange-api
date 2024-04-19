using System.Net.Http.Json;
using Azure;
using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using StockExchange.Integration.Fixtures;

namespace StockExchange.Integration.Tests;

[Collection("WebHost")]
public class FundsTests: IClassFixture<SeedUserFixture>
{
	private readonly WebHostFixture _webHostFixture;
	private readonly SeedUserFixture _seedUserFixture;


	public FundsTests(WebHostFixture webHostFixture, SeedUserFixture seedUserFixture)
	{
		_webHostFixture = webHostFixture;
		_seedUserFixture = seedUserFixture;
		ResetBalance();
	}

	[Fact]
	public async Task TestFundData()
	{
		// Arrange 
		using var http = _seedUserFixture.HttpClient();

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
		using var http = _seedUserFixture.HttpClient();
		DepositFundsCommand command = new DepositFundsCommand();
		command.Balance = 500m;

		// Act
		var response = await http.PutAsJsonAsync("api/v1/funds/deposit", command);
		response.EnsureSuccessStatusCode();

		// Assert
		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
		UserEntity user = context.Users.First(e => e.APIkey == _seedUserFixture.ApiKey)!;

		Assert.Equal(1500m, user.Balance);
	}

	[Fact]
	public async Task TestFundsWithdraw()
	{
		// Arrange 
		using var http = _seedUserFixture.HttpClient();
		WithdrawFundsCommand command = new WithdrawFundsCommand();
		command.Balance = 500m;

		// Act
		var response = await http.PutAsJsonAsync("api/v1/funds/withdraw", command);
		response.EnsureSuccessStatusCode();


		// Assert
		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
		UserEntity user = context.Users.First(e => e.APIkey == _seedUserFixture.ApiKey)!;

		Assert.Equal(500m, user.Balance);
	}

	private void ResetBalance() {

		using var scope = _webHostFixture.Host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
		UserEntity user = context.Users.First(e => e.APIkey == _seedUserFixture.ApiKey)!;
		user.Balance = 1000m;
		context.SaveChanges();
	}

}