using stock_exchange_api.Application.Constants;
using System.Security.Claims;
using static stock_exchange_api.Services.IUserService;

namespace stock_exchange_api.Services;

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

        string UserId = user.Claims.First(e => e.Type == CustomClaimType.UserId).Value;
        string Name = user.Claims.First(e => e.Type == CustomClaimType.Name).Value;
        string Email = user.Claims.First(e => e.Type == CustomClaimType.Email).Value;

        return new UserSession()
        {
            Id = Guid.Parse(UserId),
            Name = Name,
            Email = Email,
        };
    }
}
