using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StockExchange.API.Application.Constants;
using StockExchange.API.Database;

namespace StockExchange.API.Application.Authentication;

public class ApiKeyAuthenticationHandler : AuthenticationHandler<ApiKeyAuthenticationOptions>
{
    private readonly IServiceProvider _serviceProvider;
    
    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<ApiKeyAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IServiceProvider serviceProvider
    ) : base(options, logger,
        encoder)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? userApiKey = Request.Headers[CustomHeaders.ApiKey];
        if (string.IsNullOrEmpty(userApiKey))
        {
            return AuthenticateResult.Fail("API key is missing");
        }

        using var scope = _serviceProvider.CreateScope();
        DatabaseContext dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        UserEntity? user = await dbContext.Users.FirstOrDefaultAsync(e => e.APIkey == userApiKey);
        if(user == null)
        {
            return AuthenticateResult.Fail("API key is incorrect");
        }

        ClaimsPrincipal principal = new ClaimsPrincipal();
        List<Claim> claims =
        [
            new Claim(CustomClaimType.UserId, user.Id.ToString()),
            new Claim(CustomClaimType.Name, user.Name),
            new Claim(CustomClaimType.Email, user.Email),
        ];

        ClaimsIdentity identity = new ClaimsIdentity(claims, nameof(ApiKeyAuthenticationHandler));
        principal.AddIdentity(identity);
        var ticket = new AuthenticationTicket (new ClaimsPrincipal (identity), this.Scheme.Name);
        return AuthenticateResult.Success (ticket);
    }
}