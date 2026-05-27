using Daio.Models;

namespace Daio.Services;

public interface IAdminUserService
{
    Task<List<User>> GetCustomersAsync();
    Task<User?> ToggleBanAsync(string userId);
    Task<bool> DeleteUserAsync(string userId);
}
