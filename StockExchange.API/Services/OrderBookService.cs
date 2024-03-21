using System.Collections.ObjectModel;

namespace StockExchange.API.Services;

public class OrderBookService : IOrderBookService
{
    private readonly List<ActiveOrder> _orders = new();
    
    public void AddOrder(ActiveOrder order)
    {
        lock (_orders)
        {
            _orders.Add(order);
        }
    }

    public void RemoveOrder(ActiveOrder order)
    {
        lock (_orders)
        {
            _orders.Remove(order);
        }
    }

    public ReadOnlyCollection<ActiveOrder> Orders
    {
        get
        {
            lock (_orders)
            {
                return _orders.ToList().AsReadOnly();
            }
        }
    }
}