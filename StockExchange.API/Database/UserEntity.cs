namespace StockExchange.API.Database;

public class UserEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public decimal Balance { get; set; }
    public string APIkey { get; set; }
    public List<StockInventoryEntity> stockInventories { get; set; } = new();
    public List<OrderEntity> OrderHistory { get; set; } = new();
}
