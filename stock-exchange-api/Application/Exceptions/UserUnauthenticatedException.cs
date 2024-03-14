namespace stock_exchange_api.Application.Exceptions;

public class UserUnauthenticatedException : Exception
{
    public UserUnauthenticatedException()
        :base($"User unauthenticated")
    {
    }
}
