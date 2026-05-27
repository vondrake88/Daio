using Daio.Models;

namespace Daio.Services;

public class AdminUserService : IAdminUserService
{
    private readonly ApiClient _api;

    public AdminUserService(ApiClient apiClient) => _api = apiClient;

    public async Task<List<User>> GetCustomersAsync()
    {
        var dtos = await _api.GetAsync<List<ApiAdminUserDto>>("api/users");
        if (dtos == null) return new List<User>();
        return dtos.Select(MapUser).ToList();
    }

    public async Task<User?> ToggleBanAsync(string userId)
    {
        var dto = await _api.PutAsync<ApiAdminUserDto>($"api/users/{userId}/ban", new { });
        return dto == null ? null : MapUser(dto);
    }

    public async Task<bool> DeleteUserAsync(string userId)
    {
        return await _api.DeleteAsync($"api/users/{userId}");
    }

    private static User MapUser(ApiAdminUserDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Email = dto.Email,
        Phone = dto.Phone ?? "",
        Role = Enum.TryParse<UserRole>(dto.Role, out var r) ? r : UserRole.Customer,
        IsBanned = dto.IsBanned,
    };
}
