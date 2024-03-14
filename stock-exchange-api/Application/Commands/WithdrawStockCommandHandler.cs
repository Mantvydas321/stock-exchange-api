using MediatR;
using stock_exchange_api.Application.Exceptions;
using stock_exchange_api.Database;
using stock_exchange_api.Services;

namespace stock_exchange_api.Application.Commands;

public class WithdrawStockCommandHandler : IRequestHandler<WithdrawStockCommand>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public WithdrawStockCommandHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task Handle(WithdrawStockCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }

        var stock = await _database.StockInventory.FindAsync(request.Ticker);
        if (stock == null)
        {
            throw new StockItemNotFoundException(request.Ticker);
        }

        if (stock.Count < request.Count)
        {
            throw new InsufficientStockQuantityException();
        }
        stock.Count -= request.Count;

        await _database.SaveChangesAsync(cancellationToken);
    }
}
