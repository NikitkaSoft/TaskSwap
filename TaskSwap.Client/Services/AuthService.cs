using System.Net.Http.Json;
using Blazored.LocalStorage;
using TaskSwap.Shared.DTOs;

namespace TaskSwap.Client.Services;

public class AuthService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _localStorage;
    private const string TOKEN_KEY = "authToken";

    public AuthService(HttpClient http, ILocalStorageService localStorage)
    {
        _http = http;
        _localStorage = localStorage;
    }

    public async Task<bool> Login(LoginDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", dto);
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result != null)
            {
                await _localStorage.SetItemAsync(TOKEN_KEY, result.Token);
                _http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result.Token);
                return true;
            }
        }
        return false;
    }

    public async Task<bool> Register(RegisterDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", dto);
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result != null)
            {
                await _localStorage.SetItemAsync(TOKEN_KEY, result.Token);
                _http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result.Token);
                return true;
            }
        }
        return false;
    }

    public async Task Logout()
    {
        await _localStorage.RemoveItemAsync(TOKEN_KEY);
        _http.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<bool> CheckAuth()
    {
        var token = await _localStorage.GetItemAsync<string>(TOKEN_KEY);
        if (!string.IsNullOrEmpty(token))
        {
            _http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            return true;
        }
        return false;
    }
}