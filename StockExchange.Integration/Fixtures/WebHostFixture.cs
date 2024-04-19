using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockExchange.API;
using StockExchange.API.Application.Authentication;
using StockExchange.API.Application.Constants;
using StockExchange.API.Database;
using StockExchange.API.Services;
using Testcontainers.MsSql;

namespace StockExchange.Integration.Fixtures;

[CollectionDefinition("WebHost")]
public class WebHostCollection : ICollectionFixture<WebHostFixture>;

// ReSharper disable once ClassNeverInstantiated.Global
public class WebHostFixture : IDisposable
{
    private readonly MsSqlContainer _msSqlContainer;
    private readonly WebApplication _host;

    public WebApplication Host => _host;
    public MsSqlContainer MsSqlContainer => _msSqlContainer;

    public WebHostFixture()
    {
        // Create a new MS SQL Docker Container
        _msSqlContainer = new MsSqlBuilder().Build();

        // Wait for the container to start
        _msSqlContainer.StartAsync().Wait();

        // Wait for StockExchange.API web server to start
        var startup = Startup();
        startup.Wait();
        _host = startup.Result;
    }

    public void Dispose()
    {
        _host.StopAsync().Wait();
    }

    private async Task<WebApplication> Startup()
    {
        var builder = WebApplication.CreateBuilder();

        // Add controllers
        builder.Services.AddControllers();

        // Add database context
        builder.Services.AddDbContext<DatabaseContext>(options =>
            options.UseSqlServer(_msSqlContainer.GetConnectionString())
        );

        // Add MediatR
        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());

        // Add controllers
        builder.Services.AddControllers().AddApplicationPart(typeof(Program).Assembly);

        // Add services
        builder.Services.AddTransient<IUserService, UserService>();
        builder.Services.AddTransient<IExpireService, ExpireService>();
        builder.Services.AddTransient<IFulfilmentService, FulfilmentService>();
        builder.Services.AddTransient<ISettlementService, SettlementService>();
        builder.Services.AddTransient<IStockService, StockService>();
        builder.Services.AddHttpContextAccessor();

        // skip background tasks

        // Add authentication
        builder.Services
            .AddAuthentication(opt => { opt.DefaultScheme = SecurityScheme.ApiKey; })
            .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(SecurityScheme.ApiKey, _ => { });

        // Configure JSON options
        builder.Services.ConfigureHttpJsonOptions(options => { options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()); });
        builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        builder.WebHost.UseUrls("http://localhost:5328");

        // skip swagger

        var app = builder.Build();

        app.UseRequestLocalization("en-US");
        
        // Migration
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

            await context.Database.MigrateAsync();
        }

        app.UseAuthorization();
        app.MapControllers();
        await app.StartAsync();

        return app;
    }

    public HttpClient HttpClient(string apiKey)
    {
        var hostUri = new Uri(_host.Urls.First());
        var http = new HttpClient();
        http.DefaultRequestHeaders.Add("X-API-KEY", apiKey);
        http.BaseAddress = hostUri;
        return http;
    }
}