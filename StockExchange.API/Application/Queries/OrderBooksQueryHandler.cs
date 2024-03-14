using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Queries;

public class OrderBooksQueryHandler : IRequestHandler<OrderBooksQuery, List<ActiveOrderEntity>>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public OrderBooksQueryHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }
    public async Task<List<ActiveOrderEntity>> Handle(OrderBooksQuery request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }


        return await _database.ActiveOrders
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);
    }
}
