using System.Net.Http.Json;
using Microsoft.JSInterop;

namespace SIGIP.Web.Services;

/// <summary>Cliente HTTP tipado para autenticación contra SIGIP.API. El token se guarda
/// en memoria + almacenamiento local del navegador para persistir la sesión.</summary>
public class AuthApiService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;

    public string? Token { get; private set; }

    public AuthApiService(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", new { email, password });
        if (!response.IsSuccessStatusCode) return false;

        var resultado = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        if (resultado is null) return false;

        Token = resultado.Token;
        _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
        await _js.InvokeVoidAsync("sessionStorage.setItem", "sigip_token", Token);
        return true;
    }

    private record LoginResponseDto(string Token, string Email, IEnumerable<string> Roles);
}
