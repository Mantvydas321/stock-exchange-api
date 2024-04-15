using StockExchange.Bot;
using StockExchange.Bot.Models;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;


public class Program
{
	static async Task Main(string[] args)
	{
		await Task.Delay(TimeSpan.FromSeconds(5));
		using var restClient = new RestClient();
		
		Random random = new Random();
		Array values = Enum.GetValues(typeof(OrderTypes));
		string[] tickers = ["EQNR", "GOGL", "NHY", "TEL"];

		while (true)
		{
			var balance = await restClient.GetBalance();
			var portfolio = await restClient.GetPortfolio();

			if (balance.Balance < 100000)
			{
				// Generate a random deposit ammount within the specified range
				decimal minValue = 10000.00m;
				decimal maxValue = 250000.00m;
				decimal randomDepositAmmount = (decimal)random.NextDouble() * (maxValue - minValue) + minValue;

				await restClient.PutBalance(randomDepositAmmount);
			}

			// Choose a random order type Buy or Sell
			OrderTypes randomOrderType = (OrderTypes)values.GetValue(random.Next(values.Length));

			// Choose a random ticker
			int randomTicker = random.Next(tickers.Length);

			// Choose a random pirce between 1 NOK and 250 NOK
			decimal minPrice = 1;
			decimal maxPrice = 250;
			decimal randomPrice = (decimal)random.NextDouble() * (maxPrice - minPrice) + minPrice;

			// Choose a random volume between 1 and 
			int randomVolume = random.Next(1, 250);

			DateTime expiration = DateTime.UtcNow + TimeSpan.FromMinutes(5);

			if (randomOrderType == OrderTypes.Buy)
			{
				await restClient.PostBuyOrder(randomVolume, randomPrice, expiration, tickers[randomTicker]);
			}

			// Choose a random ticker out of the bots portfolio
			int randomPortfolioTickerIndex = random.Next(0, portfolio.Count);
			PortfolioDto randomPortfolioTicker = portfolio[randomPortfolioTickerIndex];

			// Choose a random volume from 1 and the number of stocks in the bots current portfolio
			int minVolume = 1;
			int maxVolume = randomPortfolioTicker.Count;
			int randomSellOrderVolume = random.Next(minVolume, maxVolume);

			
			if (randomOrderType == OrderTypes.Sell)
			{
				await restClient.PostSellOrder(randomSellOrderVolume, randomPrice, expiration, randomPortfolioTicker.Ticker);
			}
			await Task.Delay(TimeSpan.FromMinutes(1));
		}

	}
}