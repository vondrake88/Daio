using Daio.Models;

namespace Daio.Services;

public class AuthService : IAuthService
{
    private readonly ApiClient _api;
    private User? _currentUser;

    public AuthService(ApiClient apiClient) => _api = apiClient;

    public User? CurrentUser => _currentUser;
    public UserRole CurrentRole => _currentUser?.Role ?? UserRole.Guest;
    public bool IsAuthenticated => _currentUser != null;

    public async Task<bool> LoginAsync(string email, string password)
    {
        var response = await _api.PostAsync<ApiLoginResponse>("api/auth/login", new { email, password });
        if (response == null) return false;
        await _api.SaveTokenAsync(response.Token);
        _currentUser = MapUser(response.User);
        return true;
    }

    public async Task<bool> RegisterAsync(string name, string email, string password, string phone)
    {
        var response = await _api.PostAsync<ApiLoginResponse>("api/auth/register",
            new { name, email, password, phone });
        if (response == null) return false;
        await _api.SaveTokenAsync(response.Token);
        _currentUser = MapUser(response.User);
        return true;
    }

    public Task LogoutAsync()
    {
        _currentUser = null;
        _api.ClearToken();
        return Task.CompletedTask;
    }

    public async Task TryRestoreSessionAsync()
    {
        var token = await _api.GetTokenAsync();
        if (string.IsNullOrEmpty(token)) return;
        var dto = await _api.GetAsync<ApiUserDto>("api/auth/me");
        if (dto != null)
            _currentUser = MapUser(dto);
        else
            _api.ClearToken(); // token expired or invalid
    }

    private static User MapUser(ApiUserDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Email = dto.Email,
        Role = Enum.TryParse<UserRole>(dto.Role, out var r) ? r : UserRole.Customer
    };
}
