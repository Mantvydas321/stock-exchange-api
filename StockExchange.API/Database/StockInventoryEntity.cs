using System.ComponentModel.DataAnnotations;

namespace StockExchange.API.Database;

public class StockInventoryEntity
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; }

    public string Ticker { get; set; }
    public StockEntity Stock { get; set; }
    
    public int Count { get; set; }
    
    [Timestamp]
    public byte[] Version { get; set; }
}
