using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Bot.Models;

public class OrderDto
{
	public OrderTypes OrderType { get; set; }
	public int Volume { get; set; }
	public decimal Price { get; set; }
	public DateTime Expiration { get; set; }
	public string Ticker { get; set; }
}
