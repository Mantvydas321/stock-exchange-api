using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using stock_exchange_api.Application.Constants;
using stock_exchange_api.Database;
using System.Net;
using System.Security.Claims;

namespace stock_exchange_api.Application.Authentication;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IServiceProvider _serviceProvider;

    public ApiKeyMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
    {
        _next = next;
        _serviceProvider = serviceProvider;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        string? userApiKey = context.Request.Headers[CustomHeaders.ApiKey];
        if (string.IsNullOrEmpty(userApiKey))
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            return;
        }

        using var scope = _serviceProvider.CreateScope();
        DatabaseContext dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        //Console.WriteLine(CustomHeaders.ApiKey + ":" + userApiKey);
       
        UserEntity? user = await dbContext.Users.FirstOrDefaultAsync(e => e.APIkey == userApiKey);
        if(user == null)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            return;
        }

        ClaimsPrincipal principal = new ClaimsPrincipal();
        List<Claim> claims =
        [
            new Claim(CustomClaimType.UserId, user.Id.ToString()),
            new Claim(CustomClaimType.Name, user.Name),
            new Claim(CustomClaimType.Email, user.Email),
        ];

        ClaimsIdentity identity = new ClaimsIdentity(claims, "Custom");
        principal.AddIdentity(identity);
        context.User = principal;

        await _next(context);
    }
}   