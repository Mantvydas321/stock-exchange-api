using MediatR;
using stock_exchange_api.Application.Data;
using stock_exchange_api.Application.Exceptions;
using stock_exchange_api.Database;
using stock_exchange_api.Services;

namespace stock_exchange_api.Application.Commands;

public class CreateSellOrderCommandHandler : IRequestHandler<CreateSellOrderCommand>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public CreateSellOrderCommandHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task Handle(CreateSellOrderCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if(user == null)
        {
            throw new UserUnauthenticatedException();
        }
        var orderId = Guid.NewGuid();
        var entityHistory = new OrderHistoryEntity
        {
            Id = orderId,
            Price = request.Price,
            Expiration = request.Expiration,
            Ticker = request.Ticker,
            Status = OrderStatus.Unfilled,
            OrderType = OrderType.Sell,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            UserId = user.Id,
        };
        _database.OrderHistory.Add(entityHistory);
        var entityActive = new ActiveOrderEntity
        {
            Id = orderId,
            Volume = request.Volume,
            Price = request.Price,
            Expiration = request.Expiration,
            Ticker = request.Ticker,
            Status = OrderStatus.Unfilled,
            OrderType = OrderType.Sell,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            UserId = user.Id,
        };
        _database.ActiveOrders.Add(entityActive);
        await _database.SaveChangesAsync(cancellationToken);
    }
}
