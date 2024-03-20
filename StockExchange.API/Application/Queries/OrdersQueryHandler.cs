using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Queries;

public class OrdersQueryHandler : IRequestHandler<OrdersQuery, List<ActiveOrderEntity>>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _user;

    public OrdersQueryHandler(DatabaseContext database, IUserService user)
    {
        _database = database;
        _user = user;
    }

    public async Task<List<ActiveOrderEntity>> Handle(OrdersQuery request, CancellationToken cancellationToken)
    {
        var user = _user.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }
        
        return await _database.ActiveOrders
            .Where(p => p.UserId == user.Id)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);
    }
}
