using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;
using System.Data;

namespace StockExchange.API.Application.Commands;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;
    private readonly IOrderBookService _orderBook;

    public CancelOrderCommandHandler(DatabaseContext database, IUserService userService, IOrderBookService orderBook)
    {
        _database = database;
        _userService = userService;
        _orderBook = orderBook;
    }

    public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }

        var entity = await _database.Orders.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken: cancellationToken);

        if(entity == null)
        {
            throw new OrderNotFoundException(request.Id);
        }

        if(entity.Status == OrderStatus.Filled)
        {
            throw new OrderIsFilledException(request.Id);
        }

        if(entity.Status == OrderStatus.PartiallyFilled)
        {
            throw new OrderIsPartiallyFilledException(request.Id);
        }

        if(entity.Status == OrderStatus.Unfilled)
        {
            entity.Status = OrderStatus.Cancelled;
        }

        if(user.Id != entity.UserId)
        {
            throw new OrderIsNotYoursException(entity.Id);
        }
        await _database.SaveChangesAsync(cancellationToken);
    }
}
