using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace StockExchange.Integration.Fixtures;

public class SeedUserFixture
{
	private WebHostFixture _webHostFixture;
	private string _apiKey;

	public string ApiKey => _apiKey;

	public Guid UserId = Guid.NewGuid();


	public SeedUserFixture(WebHostFixture webHostFixture)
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
			Id = UserId,
			Name = "Test User",
			Email = "example@example.com",
			Balance = 1000,
			APIkey = _apiKey
		};
		context.Users.Add(user);
		context.SaveChanges();
	}


	public HttpClient HttpClient() {
		var hostUri = new Uri(_webHostFixture.Host.Urls.First());
		var http = new HttpClient();
		http.DefaultRequestHeaders.Add("X-API-KEY", ApiKey);
		http.BaseAddress = hostUri;
		return http;
	}


}
