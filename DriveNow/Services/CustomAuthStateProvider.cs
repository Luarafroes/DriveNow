using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace DriveNow.Services;

public record SessionUser(string Username, string Role);

public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private const string StorageKey = "drivenow-user";
    private readonly ProtectedSessionStorage _storage;

    public CustomAuthStateProvider(ProtectedSessionStorage storage)
    {
        _storage = storage;
    }

    // Blazor calls this whenever it needs to know "who is the current user?"
    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var result = await _storage.GetAsync<SessionUser>(StorageKey);
            if (result.Success && result.Value is not null)
                return new AuthenticationState(CreatePrincipal(result.Value));
        }
        catch (Exception)
        {
            // Storage unavailable or data unreadable: treat as logged out
        }

        return Anonymous();
    }

    public async Task SignInAsync(SessionUser user)
    {
        await _storage.SetAsync(StorageKey, user);
        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(CreatePrincipal(user))));
    }

    public async Task SignOutAsync()
    {
        await _storage.DeleteAsync(StorageKey);
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous()));
    }

    private static AuthenticationState Anonymous() =>
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    private static ClaimsPrincipal CreatePrincipal(SessionUser user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };
        // The authenticationType string is what makes IsAuthenticated = true
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "DriveNowAuth"));
    }
}