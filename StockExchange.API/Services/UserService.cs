using StockExchange.API.Application.Constants;
using System.Security.Claims;
using static StockExchange.API.Services.IUserService;

namespace StockExchange.API.Services;

public class UserService : IUserService
{
    private readonly IHttpContextAccessor _contextAccessor;

    public UserService(IHttpContextAccessor contextAccessor)
    {
        _contextAccessor = contextAccessor;
    }

    public UserSession? GetCurrentUserSession()
    {
        ClaimsPrincipal? user = _contextAccessor.HttpContext?.User;
        if (user == null) return null;
        if (user.Identity?.IsAuthenticated != true) return null;

        string userId = user.Claims.First(e => e.Type == CustomClaimType.UserId).Value;
        string name = user.Claims.First(e => e.Type == CustomClaimType.Name).Value;
        string email = user.Claims.First(e => e.Type == CustomClaimType.Email).Value;

        return new UserSession()
        {
            Id = Guid.Parse(userId),
            Name = name,
            Email = email,
        };
    }
}
