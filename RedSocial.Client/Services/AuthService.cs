using System.Net.Http.Headers;
using System.Net.Http.Json;
using Blazored.LocalStorage;
using RedSocial.Client.Models;

namespace RedSocial.Client.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> Register(RegisterDto registerDto);
    Task<AuthResponseDto?> Login(LoginDto loginDto);
    Task Logout();
    Task<string?> GetToken();
    Task<UserDto?> GetCurrentUser();
}

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;

    public AuthService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public async Task<AuthResponseDto?> Register(RegisterDto registerDto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/auth/register", registerDto);
            
            if (response.IsSuccessStatusCode)
            {
                var authResponse = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
                if (authResponse != null)
                {
                    await _localStorage.SetItemAsync("authToken", authResponse.Token);
                    await _localStorage.SetItemAsync("currentUser", authResponse.User);
                }
                return authResponse;
            }
            
            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<AuthResponseDto?> Login(LoginDto loginDto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/auth/login", loginDto);
            
            if (response.IsSuccessStatusCode)
            {
                var authResponse = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
                if (authResponse != null)
                {
                    await _localStorage.SetItemAsync("authToken", authResponse.Token);
                    await _localStorage.SetItemAsync("currentUser", authResponse.User);
                }
                return authResponse;
            }
            
            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task Logout()
    {
        await _localStorage.RemoveItemAsync("authToken");
        await _localStorage.RemoveItemAsync("currentUser");
    }

    public async Task<string?> GetToken()
    {
        return await _localStorage.GetItemAsync<string>("authToken");
    }

    public async Task<UserDto?> GetCurrentUser()
    {
        return await _localStorage.GetItemAsync<UserDto>("currentUser");
    }
}
