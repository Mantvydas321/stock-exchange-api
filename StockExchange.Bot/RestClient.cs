using StockExchange.Bot.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Bot;

public class RestClient : IDisposable
{
	private readonly HttpClient _client;

	public RestClient()
	{
		_client = new HttpClient();

		_client.BaseAddress = new Uri("http://localhost:5197/");
		_client.DefaultRequestHeaders.Accept.Clear();
		_client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		_client.DefaultRequestHeaders.Add("X-Api-Key", "ZfNbwdbSSgKYtTuGIUrxlOyPWTyMHsTC");
	}

	public async Task<BalanceDto?> GetBalance()
    {
        //GET Method
        BalanceDto? balance = await _client.GetFromJsonAsync<BalanceDto>("api/v1/funds");
        if (balance != null)
        {
            Console.WriteLine("Balance on this account is: {0}", balance.Balance);
        }
        else
        {
            Console.WriteLine("Internal server Error");
        }
        return balance;
    }

    public async Task PutBalance(decimal depositAmmount)
    {
		//PUT Method
		var balanceDeposit = new BalanceDto { Balance = depositAmmount };
		HttpResponseMessage response = await _client.PutAsJsonAsync("api/v1/funds/deposit", balanceDeposit);
		if (response.IsSuccessStatusCode)
		{
			Console.WriteLine("Success deposited {0} NOK to this account", depositAmmount);
		}
	}

    public async Task PostBuyOrder(int volume , decimal price, DateTime expiration, string ticker)
    {
		// POST method
		var order = new OrderDto() { OrderType = OrderTypes.Buy, Volume = volume, Price = price, Expiration = expiration, Ticker = ticker };
		HttpResponseMessage response = await _client.PostAsJsonAsync("api/v1/orders", order);
		if (response.IsSuccessStatusCode)
		{
			// Get the URI of the created resource.
			Uri returnUrl = response.Headers.Location;
			Console.WriteLine("Created order with data - Type: {0}, Volume: {1}, Price: {2}, Expiration {3}, Ticker {4} ", order.OrderType, order.Volume, order.Price, order.Expiration, order.Ticker);
		}
	}

	public async Task<List<PortfolioDto>?> GetPortfolio()
	{
		//GET Method
		List<PortfolioDto>? portfolio = await _client.GetFromJsonAsync<List<PortfolioDto>>("api/v1/portfolio");
		if (portfolio != null)
		{
			foreach (var item in portfolio)
			{
				Console.WriteLine("Portfolio on this account for ticker {0} is {1}", item.Ticker, item.Count);
			}
		}
		else
		{
			Console.WriteLine("Internal server Error");
		}
		return portfolio;
	}

	public async Task PostSellOrder(int volume, decimal price, DateTime expiration, string ticker)
	{
		// POST method
		var order = new OrderDto() { OrderType = OrderTypes.Sell, Volume = volume, Price = price, Expiration = expiration, Ticker = ticker };
		HttpResponseMessage response = await _client.PostAsJsonAsync("api/v1/orders", order);
		if (response.IsSuccessStatusCode)
		{
			// Get the URI of the created resource.
			Uri returnUrl = response.Headers.Location;
			Console.WriteLine("Created order with data - Type: {0}, Volume: {1}, Price: {2}, Expiration {3}, Ticker {4} ", order.OrderType, order.Volume, order.Price, order.Expiration, order.Ticker);
		}
	}

	public void Dispose()
	{
		_client.Dispose();
	}
}
