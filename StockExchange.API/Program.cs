using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using StockExchange.API.Application.Authentication;
using StockExchange.API.Application.Constants;
using StockExchange.API.Database;
using StockExchange.API.Services;
using StockExchange.API.Tasks;

namespace StockExchange.API;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add database context
        builder.Services.AddDbContext<DatabaseContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")).EnableSensitiveDataLogging()
        );

        // Add MediatR
        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());

        // Add controllers
        builder.Services.AddControllers();

        // Add services
        builder.Services.AddTransient<IUserService, UserService>();
        builder.Services.AddTransient<IExpireService, ExpireService>();
        builder.Services.AddTransient<IFulfilmentService, FulfilmentService>();
        builder.Services.AddTransient<ISettlementService, SettlementService>();
        builder.Services.AddTransient<IStockService, StockService>();
        builder.Services.AddHttpContextAccessor();

        // Add background task
        builder.Services.AddHostedService<ExpireTask>();
        builder.Services.AddHostedService<FulfilmentTask>();
        builder.Services.AddHostedService<SettlementTask>();

        // Add authentication
        builder.Services
            .AddAuthentication(opt => { opt.DefaultScheme = SecurityScheme.ApiKey; })
            .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(SecurityScheme.ApiKey, opt => { });

        // Configure JSON options
        builder.Services.ConfigureHttpJsonOptions(options => { options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()); });
        builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        // Add swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(opt =>
        {
            opt.AddSecurityDefinition(SecurityScheme.ApiKey, new OpenApiSecurityScheme
            {
                Name = CustomHeaders.ApiKey,
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Description = "Authorization by X-API-KEY inside request's header",
                Scheme = SecurityScheme.ApiKey
            });


            opt.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = SecurityScheme.ApiKey
                        }
                    },
                    new List<string>()
                }
            });
        });

        var app = builder.Build();
        
        app.UseRequestLocalization("en-US");

        // Migrate and seed database
        await DatabaseContextSeed.SeedAsync(app.Services);

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseAuthorization();

        app.MapControllers();

        await app.RunAsync();
    }
}