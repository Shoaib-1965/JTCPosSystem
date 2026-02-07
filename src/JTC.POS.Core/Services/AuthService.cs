using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using JTC.POS.Core.Interfaces;
using JTC.POS.Data.Context;
using JTC.POS.Models.DTOs;
using JTC.POS.Models.Entities;
using BCrypt.Net;

namespace JTC.POS.Core.Services;

/// <summary>
/// Authentication service implementation with BCrypt password hashing
/// </summary>
public class AuthService : IAuthService
{
    private readonly JtcPosDbContext _context;
    private readonly ILogger<AuthService> _logger;
    private readonly IAuditService _auditService;
    private UserSession? _currentSession;

    private const int MaxFailedAttempts = 10;
    private const int LockoutMinutes = 10;

    public AuthService(JtcPosDbContext context, ILogger<AuthService> logger, IAuditService auditService)
    {
        _context = context;
        _logger = logger;
        _auditService = auditService;
    }

    public bool IsLoggedIn => _currentSession != null && _currentSession.ExpiresAt > DateTime.Now;

    public UserSession? GetCurrentSession() => _currentSession;

    public async Task<LoginResult> LoginAsync(LoginRequest request)
    {
        try
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username.ToLower() == request.Username.ToLower());

            if (user == null)
            {
                _logger.LogWarning("Login attempt for non-existent user: {Username}", request.Username);
                return new LoginResult { Success = false, Message = "Invalid username or password" };
            }

            // Check if account is locked
            if (user.IsLocked && user.LockoutEndTime.HasValue && user.LockoutEndTime > DateTime.Now)
            {
                var remainingMinutes = (int)(user.LockoutEndTime.Value - DateTime.Now).TotalMinutes;
                _logger.LogWarning("Login attempt on locked account: {Username}", request.Username);
                return new LoginResult 
                { 
                    Success = false, 
                    Message = $"Account is locked. Try again in {remainingMinutes} minutes." 
                };
            }

            // Check if account is active
            if (!user.IsActive)
            {
                _logger.LogWarning("Login attempt on inactive account: {Username}", request.Username);
                return new LoginResult { Success = false, Message = "Account is disabled" };
            }

            // Verify password
            bool passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!passwordValid)
            {
                user.FailedLoginAttempts++;
                
                if (user.FailedLoginAttempts >= MaxFailedAttempts)
                {
                    user.IsLocked = true;
                    user.LockoutEndTime = DateTime.Now.AddMinutes(LockoutMinutes);
                    _logger.LogWarning("Account locked due to failed attempts: {Username}", request.Username);
                }

                await _context.SaveChangesAsync();
                
                await _auditService.LogAsync("LoginFailed", "JTC_Users", user.UserId.ToString());
                
                return new LoginResult { Success = false, Message = "Invalid username or password" };
            }

            // Successful login
            user.FailedLoginAttempts = 0;
            user.IsLocked = false;
            user.LockoutEndTime = null;
            user.LastLoginAt = DateTime.Now;
            await _context.SaveChangesAsync();

            // Create session
            _currentSession = new UserSession
            {
                UserId = user.UserId,
                Username = user.Username,
                FullName = user.FullName,
                RoleName = user.Role?.RoleName ?? "User",
                RoleId = user.RoleId ?? 0,
                LoginTime = DateTime.Now,
                ExpiresAt = DateTime.Now.AddMinutes(30)
            };

            await _auditService.LogAsync("LoginSuccess", "JTC_Users", user.UserId.ToString());

            _logger.LogInformation("User logged in: {Username}", request.Username);

            return new LoginResult 
            { 
                Success = true, 
                Message = "Login successful",
                Session = _currentSession
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for user: {Username}", request.Username);
            return new LoginResult { Success = false, Message = "An error occurred during login" };
        }
    }

    public async Task<bool> LogoutAsync()
    {
        if (_currentSession != null)
        {
            await _auditService.LogAsync("Logout", "JTC_Users", _currentSession.UserId.ToString());
            _logger.LogInformation("User logged out: {Username}", _currentSession.Username);
        }
        
        _currentSession = null;
        return true;
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
            return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.UpdatedAt = DateTime.Now;
        user.UpdatedBy = userId;

        await _context.SaveChangesAsync();
        await _auditService.LogAsync("PasswordChanged", "JTC_Users", userId.ToString());

        return true;
    }

    public async Task<bool> ResetPasswordAsync(int userId, string newPassword)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.FailedLoginAttempts = 0;
        user.IsLocked = false;
        user.LockoutEndTime = null;
        user.UpdatedAt = DateTime.Now;
        user.UpdatedBy = _currentSession?.UserId;

        await _context.SaveChangesAsync();
        await _auditService.LogAsync("PasswordReset", "JTC_Users", userId.ToString());

        return true;
    }
}
