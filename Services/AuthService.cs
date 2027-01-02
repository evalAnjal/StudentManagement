using Microsoft.EntityFrameworkCore;
using studentManagement.Data;
using studentManagement.Models;

namespace studentManagement.Services;

public class AuthService
{
    private readonly AppDbContext _db;

    public bool IsAuthenticated { get; private set; }
    public event Action? OnAuthStateChanged;
    

    // AppDbContext is injected automatically by Dependency Injection
    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> HasAccountAsync()
        => await _db.UsersAuth.AnyAsync();

    public async Task<(bool Ok, string Message)> SetupAccountAsync(
        string username, string password, string? pin, string question, string answer)
    {
        try
        {
            if (await _db.UsersAuth.AnyAsync())
                return (false, "An account already exists.");

            var user = new UserAuth
            {
                Username = username.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                PinHash = string.IsNullOrWhiteSpace(pin) ? null : BCrypt.Net.BCrypt.HashPassword(pin.Trim()),
                SecurityQuestion = question.Trim(),
                SecurityAnswerHash = BCrypt.Net.BCrypt.HashPassword(answer.Trim().ToLowerInvariant()),
                UpdatedAt = DateTime.UtcNow
            };

            _db.UsersAuth.Add(user);
            await _db.SaveChangesAsync();

            IsAuthenticated = true;
            OnAuthStateChanged?.Invoke();
            return (true, "Account created.");
        }
        catch (Exception ex)
        {
            return (false, $"Setup failed: {ex.Message}");
        }
    }

    public async Task<bool> LoginWithPasswordAsync(string username, string password)
    {
        var user = await _db.UsersAuth
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username.Trim());

        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return false;

        IsAuthenticated = true;
        OnAuthStateChanged?.Invoke();
        return true;
    }

    public async Task<bool> LoginWithPinAsync(string pin)
    {
        var user = await _db.UsersAuth.AsNoTracking().FirstOrDefaultAsync();
        if (user?.PinHash == null || !BCrypt.Net.BCrypt.Verify(pin.Trim(), user.PinHash))
            return false;

        IsAuthenticated = true;
        OnAuthStateChanged?.Invoke();
        return true;
    }

    public void Lock()
    {
        IsAuthenticated = false;
        OnAuthStateChanged?.Invoke();
    }

    public async Task<string?> GetSecurityQuestionAsync()
        => await _db.UsersAuth.AsNoTracking().Select(u => u.SecurityQuestion).FirstOrDefaultAsync();

    public async Task<(bool Ok, string Message)> ResetPasswordAsync(string answer, string newPassword, string? newPin)
    {
        var user = await _db.UsersAuth.FirstOrDefaultAsync();
        if (user == null)
            return (false, "No account found.");

        if (!BCrypt.Net.BCrypt.Verify(answer.Trim().ToLowerInvariant(), user.SecurityAnswerHash))
            return (false, "Incorrect security answer.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        if (!string.IsNullOrWhiteSpace(newPin))
            user.PinHash = BCrypt.Net.BCrypt.HashPassword(newPin.Trim());

        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, "Password/PIN reset successfully.");
    }

    public async Task<(bool Ok, string Message)> ChangeCredentialsAsync(string currentPassword, string newPassword, string? newPin)
    {
        var user = await _db.UsersAuth.FirstOrDefaultAsync();
        if (user == null || !BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
            return (false, "Current password is incorrect.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        if (!string.IsNullOrWhiteSpace(newPin))
            user.PinHash = BCrypt.Net.BCrypt.HashPassword(newPin.Trim());

        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, "Credentials updated.");
    }
}