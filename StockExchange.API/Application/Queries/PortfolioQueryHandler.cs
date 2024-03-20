using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Queries;

public class PortfolioQueryHandler : IRequestHandler<PortfolioQuery, List<PortfolioData>>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public PortfolioQueryHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

	async Task<List<PortfolioData>> IRequestHandler<PortfolioQuery, List<PortfolioData>>.Handle(PortfolioQuery request, CancellationToken cancellationToken)
	{
		var user = _userService.GetCurrentUserSession();
		if (user == null)
		{
			throw new UserUnauthenticatedException();
		}

		return await _database.StockInventory
			.Where(p => p.UserId == user.Id)
			.Select(e => new PortfolioData()
			{
				Ticker = e.Ticker,
				Count = e.Count,
			})
			.ToListAsync(cancellationToken);
	}
}
