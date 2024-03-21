using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;
using System.Data;

namespace StockExchange.API.Application.Queries;


public class OrderQueryHandler : IRequestHandler<OrderQuery, OrderEntity>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _user;

    public OrderQueryHandler(DatabaseContext database, IUserService user)
    {
        _database = database;
        _user = user;
    }

    // TODO return OrderData
    public async Task<OrderEntity> Handle(OrderQuery request, CancellationToken cancellationToken)
    {
        var user = _user.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }
        var entity = await _database.Orders.FirstOrDefaultAsync(p => p.Id == request.OrderId, cancellationToken: cancellationToken);
        if(entity != null && user.Id == entity.UserId)
        {
            return entity;
        }
        else
        {
            throw new OrderIsNotYoursException(request.OrderId);
        }
        
           
    }
}
