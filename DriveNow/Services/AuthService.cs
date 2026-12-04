namespace DriveNow.Services;

public class AuthService
{
    private readonly CustomAuthStateProvider _provider;

    // Hardcoded users are allowed by the brief
    private static readonly List<(string Username, string Password, string Role)> Users = new()
    {
        ("admin", "Admin123!", "Admin"),
        ("staff", "Staff123!", "Staff")
    };

    public AuthService(CustomAuthStateProvider provider)
    {
        _provider = provider;
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        var match = Users.FirstOrDefault(u =>
            string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase)
            && u.Password == password);

        if (match.Username is null)
            return false;

        await _provider.SignInAsync(new SessionUser(match.Username, match.Role));
        return true;
    }

    public Task LogoutAsync() => _provider.SignOutAsync();
}