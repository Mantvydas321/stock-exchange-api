using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Database;
using StockExchange.API.Services;

namespace StockExchange.API.Application.Queries;

public class FundsQueryHandler : IRequestHandler<FundsQuery, FundData>
{
    private readonly DatabaseContext _database;
    private readonly IUserService _userService;
    public FundsQueryHandler(DatabaseContext database, IUserService user)
    {
        _database = database;
        _userService = user;
    }

    public async Task<FundData> Handle(FundsQuery request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUserSession();
        if (user == null)
        {
            throw new UserUnauthenticatedException();
        }
        var userEntity = await _database.Users.FirstOrDefaultAsync(p => p.Id == user.Id, cancellationToken: cancellationToken);
        if(userEntity == null)
        {
            throw new UserUnauthenticatedException();
        }
        return new FundData() { Balance = userEntity.Balance };
    }
}
