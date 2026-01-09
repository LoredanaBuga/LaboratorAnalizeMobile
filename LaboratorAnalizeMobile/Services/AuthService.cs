using Microsoft.Maui.Storage;

namespace LaboratorAnalizeMobile.Services;

public enum UserRole
{
    None = 0,
    Admin = 1,
    Pacient = 2
}

public interface IAuthService
{
    UserRole Role { get; }
    int? PacientId { get; }

    Task LoadAsync();
    Task<bool> LoginAsync(string email, string password);
    Task LogoutAsync();
}

public class AuthService : IAuthService
{
    private const string KeyRole = "auth_role";
    private const string KeyPacientId = "auth_pacient_id";

    private readonly IUserAccountService _accounts;

    public UserRole Role { get; private set; } = UserRole.None;
    public int? PacientId { get; private set; } = null;

    private const string AdminEmail = "admin@lab.ro";
    private const string AdminPass = "admin123";

    public AuthService(IUserAccountService accounts)
    {
        _accounts = accounts;
    }

    public Task LoadAsync()
    {
        Role = (UserRole)Preferences.Get(KeyRole, (int)UserRole.None);
        var pid = Preferences.Get(KeyPacientId, 0);
        PacientId = pid > 0 ? pid : null;
        return Task.CompletedTask;
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        email = email.Trim();

        // Admin
        if (email.Equals(AdminEmail, StringComparison.OrdinalIgnoreCase) && password == AdminPass)
        {
            Role = UserRole.Admin;
            PacientId = null;

            Preferences.Set(KeyRole, (int)Role);
            Preferences.Remove(KeyPacientId);
            return true;
        }

        // Pacient din DB
        var ok = await _accounts.ValidateLoginAsync(email, password);
        if (!ok) return false;

        var pid = await _accounts.GetPacientIdByEmailAsync(email);
        if (!pid.HasValue) return false;

        Role = UserRole.Pacient;
        PacientId = pid.Value;

        Preferences.Set(KeyRole, (int)Role);
        Preferences.Set(KeyPacientId, PacientId.Value);

        return true;
    }

    public Task LogoutAsync()
    {
        Role = UserRole.None;
        PacientId = null;

        Preferences.Remove(KeyRole);
        Preferences.Remove(KeyPacientId);

        return Task.CompletedTask;
    }
}
