using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Integration.Fixtures;

public class SeedStockFixture
{
	private WebHostFixture _webHostFixture;
	private string _ticker;
	private Guid _userId = Guid.NewGuid();
	private string _apiKey;


	public string Ticker => _ticker;
	public Guid UserId => _userId;
	public string ApiKey => _apiKey;
	public SeedStockFixture(WebHostFixture webHostFixture)
	{
		_webHostFixture = webHostFixture;
		_ticker = "EQNR";

		var key = new byte[32];
		using (var generator = RandomNumberGenerator.Create())
			generator.GetBytes(key);
		_apiKey = Convert.ToBase64String(key);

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

	public HttpClient HttpClient()
	{
		var hostUri = new Uri(_webHostFixture.Host.Urls.First());
		var http = new HttpClient();
		http.DefaultRequestHeaders.Add("X-API-KEY", ApiKey);
		http.BaseAddress = hostUri;
		return http;
	}
}
