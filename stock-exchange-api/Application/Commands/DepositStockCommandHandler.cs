using MediatR;
using Microsoft.EntityFrameworkCore;
using stock_exchange_api.Application.Exceptions;
using stock_exchange_api.Database;
using stock_exchange_api.Services;

namespace stock_exchange_api.Application.Commands;

public class DepositStockCommandHandler : IRequestHandler<DepositStockCommand>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public DepositStockCommandHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task Handle(DepositStockCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }
        var existingStock = await _database.StockInventory
               .FirstOrDefaultAsync(s => s.UserId == user.Id && s.Ticker == request.Ticker, cancellationToken);

        if (existingStock != null)
        {
            existingStock.Count += request.Count;
        }
        else
        {
            var stockId = Guid.NewGuid();
            var entity = new StockInventoryEntity
            {
                Id = stockId,
                Ticker = request.Ticker,
                Count = request.Count,
                UserId = user.Id,
            };
            _database.StockInventory.Add(entity);
        }

        await _database.SaveChangesAsync(cancellationToken);
    }
}