using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Commands;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;

    public CreateOrderCommandHandler(DatabaseContext database, IUserService userService)
    {
        _database = database;
        _userService = userService;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }

        if (request.Volume <= 0)
        {
            throw new OrderVolumeTooLowException();
        }

        if (request.Price <= 0.0m)
        {
            throw new OrderPriceTooLowException();
        }

        var time = request.Expiration - DateTime.UtcNow;
        if (time < TimeSpan.FromMinutes(1))
        {
            throw new UnderAMinuteException();
        }

        if (time > TimeSpan.FromDays(30))
        {
            throw new OverAMonthException();
        }

        if (request.OrderType == OrderType.Buy)
        {
            var userDb = await _database.Users.FirstAsync(e => e.Id == user.Id, cancellationToken);
            var priceSum = request.Price * request.Volume;
            if (userDb.Balance < priceSum)
            {
                throw new NotEnoughBalanceException();
            }
        }

        if (request.OrderType == OrderType.Sell)
        {
            var stockInventory = await _database.StockInventory
                .FirstOrDefaultAsync(e => e.UserId == user.Id, cancellationToken);

            if (stockInventory == null || stockInventory.Count < request.Volume)
            {
                throw new InsuficientStockException(request.Ticker);
            }
        }

        var orderId = Guid.NewGuid();
        var entityHistory = new OrderEntity
        {
            Id = orderId,
            Price = request.Price,
            Expiration = request.Expiration,
            Ticker = request.Ticker,
            Status = OrderStatus.Active,
            OrderType = request.OrderType,
            VolumeRequested = request.Volume,
            VolumeRemaining = request.Volume,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            UserId = user.Id,
        };
        _database.Orders.Add(entityHistory);
        await _database.SaveChangesAsync(cancellationToken);

        return orderId;
    }
}