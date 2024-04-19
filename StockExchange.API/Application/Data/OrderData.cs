namespace StockExchange.API.Application.Data;

public class OrderData
{
    public required Guid Id { get; set; }
    public required int VolumeRequested { get; set; }
    public required int VolumeRemaining { get; set; }
    public required decimal Price { get; set; }
    public required DateTime Expiration { get; set; }
    public required string Ticker { get; set; }
    public required DateTime CreatedDate { get; set; }
    public required DateTime ModifiedDate { get; set; }
    public required OrderStatus Status { get; set; }
    public required OrderType OrderType { get; set; }

	public override bool Equals(object? obj)
	{
		return obj is OrderData data &&
			   Id.Equals(data.Id) &&
			   VolumeRequested == data.VolumeRequested &&
			   VolumeRemaining == data.VolumeRemaining &&
			   Price == data.Price &&
			   Expiration == data.Expiration &&
			   Ticker == data.Ticker &&
			   CreatedDate == data.CreatedDate &&
			   ModifiedDate == data.ModifiedDate &&
			   Status == data.Status &&
			   OrderType == data.OrderType;
	}

	public override int GetHashCode()
	{
		HashCode hash = new HashCode();
		hash.Add(Id);
		hash.Add(VolumeRequested);
		hash.Add(VolumeRemaining);
		hash.Add(Price);
		hash.Add(Expiration);
		hash.Add(Ticker);
		hash.Add(CreatedDate);
		hash.Add(ModifiedDate);
		hash.Add(Status);
		hash.Add(OrderType);
		return hash.ToHashCode();
	}
}
