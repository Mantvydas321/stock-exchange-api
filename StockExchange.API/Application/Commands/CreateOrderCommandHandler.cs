using MediatR;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Commands;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public CreateOrderCommandHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if(user == null)
        {
            throw new UserUnauthenticatedException();
        }
        var orderId = Guid.NewGuid();
        var entityHistory = new OrderEntity
        {
            Id = orderId,
            Price = request.Price,
            Expiration = request.Expiration,
            Ticker = request.Ticker,
            Status = OrderStatus.Unfilled,
            OrderType = request.OrderType,
            VolumeRequested = request.Volume,
            VolumeRemaining = request.Volume,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            UserId = user.Id,
        };
        _database.Orders.Add(entityHistory);
        await _database.SaveChangesAsync(cancellationToken);
    }
}
