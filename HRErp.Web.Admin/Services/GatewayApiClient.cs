using System.Net.Http.Headers;
using System.Net.Http.Json;
namespace HRErp.Web.Admin.Services;
public record LoginResultDto(string AccessToken, string RefreshToken, string Username, string Role);
public class GatewayApiClient
{
    private readonly IHttpClientFactory _factory;
    public GatewayApiClient(IHttpClientFactory factory) => _factory = factory;
    public async Task<LoginResultDto?> LoginAsync(string username, string password)
    {
        var client = _factory.CreateClient("GatewayClient");
        var resp = await client.PostAsJsonAsync("identity/api/v1/auth/login", new { username, password });
        if (!resp.IsSuccessStatusCode) return null;
        var json = await resp.Content.ReadFromJsonAsync<ApiEnvelope<LoginPayload>>();
        var data = json?.Data;
        if (data is null) return null;
        return new LoginResultDto(data.AccessToken, data.RefreshToken, data.Username, data.Role);
    }
    public HttpClient CreateAuthedClient(string accessToken)
    {
        var client = _factory.CreateClient("GatewayClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }
    private class ApiEnvelope<T> { public bool Success { get; set; } public T? Data { get; set; } }
    private class LoginPayload
    {
        public string AccessToken { get; set; } = "";
        public string RefreshToken { get; set; } = "";
        public string Username { get; set; } = "";
        public string Role { get; set; } = "";
    }
}