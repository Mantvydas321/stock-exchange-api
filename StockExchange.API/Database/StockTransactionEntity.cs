using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;

namespace StockExchange.API.Database;

public class StockTransactionEntity
{
	public Guid Id { get; set; }
	public TransactionType Type { get; set; }
	
	public string Ticker { get; set; }
	public StockEntity Stock { get; set; }

	public Guid? FromUserId { get; set; }
	public UserEntity? FromUser { get; set; }

	public Guid? ToUserId { get; set; }
	public UserEntity? ToUser { get; set; }

	public Guid? FillId { get; set; }
	public OrderFillEntity? Fill { get; set; }

	public int Volume {  get; set; }
	public DateTime CreatedDate { get; set; }
}
