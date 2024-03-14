namespace StockExchange.API.Application.Exceptions;

public class UserUnauthenticatedException : Exception
{
    public UserUnauthenticatedException()
        :base($"User unauthenticated")
    {
    }
}
