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
    private readonly IOrderBookService _orderBook;

    public CreateOrderCommandHandler(DatabaseContext database, IUserService userService, IOrderBookService orderBook)
    {
        _database = database;
        _userService = userService;
        _orderBook = orderBook;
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
            Volume = request.Volume,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            UserId = user.Id,
        };
        _database.Orders.Add(entityHistory);
        await _database.SaveChangesAsync(cancellationToken);
        
        _orderBook.AddOrder(new ActiveOrder()
        {
            Id = orderId,
            Price = request.Price,
            Expiration = request.Expiration,
            Ticker = request.Ticker,
            OrderType = request.OrderType,
            UserId = user.Id,
            Volume = request.Volume,
        });
    }
}
