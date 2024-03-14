namespace stock_exchange_api.Services;

public interface IUserService
{
    public UserSession? GetCurrentUserSession();

    public class UserSession
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
    }
}
