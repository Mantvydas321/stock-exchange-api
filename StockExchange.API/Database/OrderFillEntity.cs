using System.ComponentModel.DataAnnotations;
using StockExchange.API.Application.Data;

namespace StockExchange.API.Database;

public class OrderFillEntity
{
    public Guid Id { get; set; }
    public int Volume { get; set; }
    public decimal Price { get; set; }
    public FillStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }
    
    public Guid BuyOrderId { get; set; }
    public OrderEntity? BuyOrder { get; set; }

    public Guid SellOrderId { get; set; }
    public OrderEntity? SellOrder { get; set; }

    public List<StockTransactionEntity>? StockTransactions { get; set; }

    public List<BalanceTransactionEntity>? BalanceTransactions { get; set;}
    
    [Timestamp]
    public byte[] Version { get; set; }
}
