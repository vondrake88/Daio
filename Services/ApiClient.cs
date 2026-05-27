using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Daio.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions _jsonOptions =
        new() { PropertyNameCaseInsensitive = true };
    private const string TokenKey = "jwt_token";

    public ApiClient(HttpClient http) => _http = http;

    public async Task<string?> GetTokenAsync()
    {
        try { return await SecureStorage.Default.GetAsync(TokenKey); }
        catch { return null; }
    }

    public async Task SaveTokenAsync(string token)
    {
        try { await SecureStorage.Default.SetAsync(TokenKey, token); }
        catch { /* SecureStorage not available on all simulators */ }
    }

    public void ClearToken() { try { SecureStorage.Default.Remove(TokenKey); } catch { } }

    private async Task<HttpRequestMessage> BuildRequest(HttpMethod method, string path, object? body = null)
    {
        var req = new HttpRequestMessage(method, path);
        var token = await GetTokenAsync();
        if (token != null)
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body != null)
            req.Content = JsonContent.Create(body);
        return req;
    }

    public async Task<T?> GetAsync<T>(string path)
    {
        try
        {
            var req = await BuildRequest(HttpMethod.Get, path);
            var res = await _http.SendAsync(req);
            if (!res.IsSuccessStatusCode) return default;
            return await res.Content.ReadFromJsonAsync<T>(_jsonOptions);
        }
        catch { return default; }
    }

    public async Task<T?> PostAsync<T>(string path, object body)
    {
        try
        {
            var req = await BuildRequest(HttpMethod.Post, path, body);
            var res = await _http.SendAsync(req);
            if (!res.IsSuccessStatusCode) return default;
            return await res.Content.ReadFromJsonAsync<T>(_jsonOptions);
        }
        catch { return default; }
    }

    public async Task<bool> PostNoContentAsync(string path, object? body = null)
    {
        try
        {
            var req = await BuildRequest(HttpMethod.Post, path, body);
            var res = await _http.SendAsync(req);
            return res.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> PutNoContentAsync(string path, object? body = null)
    {
        try
        {
            var req = await BuildRequest(HttpMethod.Put, path, body);
            var res = await _http.SendAsync(req);
            return res.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<T?> PutAsync<T>(string path, object body)
    {
        try
        {
            var req = await BuildRequest(HttpMethod.Put, path, body);
            var res = await _http.SendAsync(req);
            if (!res.IsSuccessStatusCode) return default;
            return await res.Content.ReadFromJsonAsync<T>(_jsonOptions);
        }
        catch { return default; }
    }

    public async Task<bool> DeleteAsync(string path)
    {
        try
        {
            var req = await BuildRequest(HttpMethod.Delete, path);
            var res = await _http.SendAsync(req);
            return res.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}
