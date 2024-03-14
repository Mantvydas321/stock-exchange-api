using MediatR;
using Microsoft.EntityFrameworkCore;
using stock_exchange_api.Application.Exceptions;
using stock_exchange_api.Database;
using stock_exchange_api.Services;

namespace stock_exchange_api.Application.Queries;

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
