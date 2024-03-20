using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Queries;

public class StocksQueryHandler : IRequestHandler<StocksQuery, List<StockData>>
{
	private readonly DatabaseContext _database;
	private readonly IUserService _userService;

	public StocksQueryHandler(DatabaseContext database, IUserService userService)
	{
		_database = database;
		_userService = userService;
	}

	public async Task<List<StockData>> Handle(StocksQuery request, CancellationToken cancellationToken)
	{
		return await _database.Stocks
			.Skip((request.PageNumber - 1) * request.PageSize)
			.Take(request.PageSize)
			.Select(e => new StockData
			{
				Ticker = e.Ticker,
				Name = e.Name,
			})
			.ToListAsync(cancellationToken);
	}
}
