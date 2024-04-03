using MediatR;
using Microsoft.EntityFrameworkCore;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;
using System.Data;

namespace StockExchange.API.Application.Commands;

public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _user;

    public UpdateOrderCommandHandler(DatabaseContext database, IUserService user)
    {
        _database = database;
        _user = user;
    }

    public async Task Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var user = _user.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }
        var entity = await _database.Orders.FirstOrDefaultAsync(p => p.Id == request.OrderId, cancellationToken: cancellationToken)
            ?? throw new OrderNotFoundException(request.OrderId);

        if (entity.UserId != user.Id)
        {
            throw new OrderIsNotYoursException(request.OrderId);
        }

        if (request.Volume != null)
        {
			int newVolume = (int)request.Volume;
			// Check if the new volume is greater than or equal to the current volume remaining
			if (newVolume >= entity.VolumeRemaining)
			{
				entity.VolumeRequested = newVolume;
				entity.VolumeRemaining = newVolume;
			}
			else
			{
				throw new InvalidVolumeUpdateCountException(entity.VolumeRemaining);
			}

		}
        
        if (request.Price != null)
            entity.Price = (decimal)request.Price;

        if (request.Expiration != null)
            entity.Expiration = (DateTime)request.Expiration;

        await _database.SaveChangesAsync(cancellationToken);
    }
}
