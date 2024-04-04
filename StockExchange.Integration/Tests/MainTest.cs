using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using StockExchange.API.Application.Data;
using StockExchange.API.Database;
using StockExchange.Integration.Fixtures;

namespace StockExchange.Integration.Tests;

[Collection("WebHost")]
public class MainTest
{
    private const string ApiKey = "123456";
    private readonly WebHostFixture _fixture;

    public MainTest(WebHostFixture fixture)
    {
        _fixture = fixture;
        SeedData(fixture);
    } 

    [Fact]
    public async Task TestFundData()
    {
        var hostUri = new Uri(_fixture.Host.Urls.First());
        
        using var http = new HttpClient();
        http.DefaultRequestHeaders.Add("X-API-KEY", ApiKey);
        http.BaseAddress = hostUri;
        
        var funds = await http.GetFromJsonAsync<FundData>("api/v1/funds");
        Assert.NotNull(funds);
        Assert.Equal(1000m, funds.Balance);
    }

    private static void SeedData(WebHostFixture fixture)
    {
        using var scope = fixture.Host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var user = new UserEntity()
        {
            Id = Guid.NewGuid(),
            Name = "Test User",
            Email = "example@example.com",
            Balance = 1000,
            APIkey = ApiKey
        };
        context.Users.Add(user);
        context.SaveChanges();
    }
}