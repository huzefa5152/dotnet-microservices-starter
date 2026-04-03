using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using AuthService.Models;

namespace AuthService.Services;

public class AuthServiceImpl : IAuthService
{
    private static readonly ConcurrentDictionary<string, User> Users = new();
    private readonly JwtTokenService _jwtTokenService;
    private readonly ILogger<AuthServiceImpl> _logger;

    public AuthServiceImpl(JwtTokenService jwtTokenService, ILogger<AuthServiceImpl> logger)
    {
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    public Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        if (Users.ContainsKey(request.Username.ToLowerInvariant()))
        {
            _logger.LogWarning("Registration failed: username '{Username}' already exists", request.Username);
            return Task.FromResult<AuthResponse?>(null);
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        if (!Users.TryAdd(request.Username.ToLowerInvariant(), user))
        {
            _logger.LogWarning("Registration failed: concurrent registration for '{Username}'", request.Username);
            return Task.FromResult<AuthResponse?>(null);
        }

        _logger.LogInformation("User '{Username}' registered successfully", request.Username);
        var response = _jwtTokenService.GenerateToken(user);
        return Task.FromResult<AuthResponse?>(response);
    }

    public Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        if (!Users.TryGetValue(request.Username.ToLowerInvariant(), out var user))
        {
            _logger.LogWarning("Login failed: user '{Username}' not found", request.Username);
            return Task.FromResult<AuthResponse?>(null);
        }

        if (user.PasswordHash != HashPassword(request.Password))
        {
            _logger.LogWarning("Login failed: invalid password for user '{Username}'", request.Username);
            return Task.FromResult<AuthResponse?>(null);
        }

        _logger.LogInformation("User '{Username}' logged in successfully", request.Username);
        var response = _jwtTokenService.GenerateToken(user);
        return Task.FromResult<AuthResponse?>(response);
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}
