using Daio.Models;

namespace Daio.Services;

public interface IAuthService
{
    User? CurrentUser { get; }
    UserRole CurrentRole { get; }
    bool IsAuthenticated { get; }
    Task<bool> LoginAsync(string email, string password);
    Task<bool> RegisterAsync(string name, string email, string password, string phone);
    Task LogoutAsync();
    Task TryRestoreSessionAsync();
}
