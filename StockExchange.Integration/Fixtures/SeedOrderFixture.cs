using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Integration.Fixtures;

public class SeedOrderFixture
{
	private WebHostFixture _webHostFixture;
	private Guid _orderId = Guid.NewGuid();
	private string _apiKey;

	public Guid OrderId => _orderId;
	public string ApiKey => _apiKey;

	public SeedOrderFixture(WebHostFixture webHostFixture)
	{
		_webHostFixture = webHostFixture;

		var key = new byte[32];
		using (var generator = RandomNumberGenerator.Create())
			generator.GetBytes(key);
		_apiKey = Convert.ToBase64String(key);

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

	public HttpClient HttpClient()
	{
		var hostUri = new Uri(_webHostFixture.Host.Urls.First());
		var http = new HttpClient();
		http.DefaultRequestHeaders.Add("X-API-KEY", ApiKey);
		http.BaseAddress = hostUri;
		return http;
	}
}
