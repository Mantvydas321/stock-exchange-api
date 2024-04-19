using System.Security.Cryptography;

namespace StockExchange.Integration.Utils;

public static class ApiKeyGenerator
{
    public static string Generate()
    {
        var key = new byte[32];
        using var generator = RandomNumberGenerator.Create();
        generator.GetBytes(key);
        return Convert.ToBase64String(key);
    }
}