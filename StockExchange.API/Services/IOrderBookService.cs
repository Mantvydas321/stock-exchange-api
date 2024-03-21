using System.Collections.ObjectModel;
using StockExchange.API.Application.Data;

namespace StockExchange.API.Services;

public interface IOrderBookService
{
    void AddOrder(ActiveOrder order);
    void RemoveOrder(ActiveOrder order);
    ReadOnlyCollection<ActiveOrder> Orders { get; }
}


public class ActiveOrder
{
    public required Guid Id { get; set; }
    public required OrderType OrderType { get; set; }
    public required decimal Price { get; set; }
    public required int Volume { get; set; }
    public required Guid UserId { get; set; }
    public required string Ticker { get; set; }
    public required DateTime Expiration { get; set; }

}