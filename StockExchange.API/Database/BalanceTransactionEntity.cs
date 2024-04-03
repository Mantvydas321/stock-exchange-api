using StockExchange.API.Application.Data;

namespace StockExchange.API.Database;

public class BalanceTransactionEntity
{
	public Guid Id { get; set; }
	public TransactionType Type { get; set; }

	public Guid? FromUserId { get; set; }
	public UserEntity? FromUser { get; set; }

	public Guid? ToUserId { get; set; }
	public UserEntity? ToUser { get; set; }

	public Guid? FillId { get; set; }
	public OrderFillEntity? Fill { get; set; }

	public decimal Amount { get; set; }
	public DateTime CreatedDate { get; set; }
}
