using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using UserAPI.Models.DTOs;
using UserAPI.Models.Entities;

namespace UserAPI.Services;

/// <summary>
/// Service for generating and validating secure tokens.
/// </summary>
public class TokenService
{
    private readonly IConfiguration _configuration;
    private readonly byte[] _key;
    private readonly byte[] _iv;
    private readonly int _sessionTimeoutMinutes;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;

        // Get encryption key from environment - required for security
        var keyString = Environment.GetEnvironmentVariable("TOKEN_ENCRYPTION_KEY") ??
                       _configuration["TokenSettings:EncryptionKey"];

        if (string.IsNullOrEmpty(keyString))
        {
            throw new InvalidOperationException("TOKEN_ENCRYPTION_KEY environment variable or TokenSettings:EncryptionKey configuration is required for token security.");
        }

        // Get IV from environment - required for security
        var ivString = Environment.GetEnvironmentVariable("TOKEN_ENCRYPTION_IV") ??
                      _configuration["TokenSettings:EncryptionIV"];

        if (string.IsNullOrEmpty(ivString))
        {
            throw new InvalidOperationException("TOKEN_ENCRYPTION_IV environment variable or TokenSettings:EncryptionIV configuration is required for token security.");
        }

        // Get session timeout from environment - default to 60 minutes
        var timeoutString = Environment.GetEnvironmentVariable("SESSION_TIMEOUT_MINUTES") ??
                           _configuration["TokenSettings:SessionTimeoutMinutes"] ??
                           "60";

        if (!int.TryParse(timeoutString, out _sessionTimeoutMinutes) || _sessionTimeoutMinutes <= 0)
        {
            _sessionTimeoutMinutes = 60; // Default fallback
        }

        _key = Encoding.UTF8.GetBytes(keyString.PadRight(32, '0').Substring(0, 32));
        _iv = Encoding.UTF8.GetBytes(ivString.PadRight(16, '0').Substring(0, 16));
    }

    /// <summary>
    /// Generates a secure token for an authenticated user.
    /// </summary>
    /// <param name="user">The authenticated user.</param>
    /// <returns>A secure token containing user information.</returns>
    public string GenerateToken(User user)
    {
        var tokenData = $"{user.Id}:{user.Username}:{user.Role}:{DateTime.UtcNow.Ticks}";
        return Encrypt(tokenData);
    }

    /// <summary>
    /// Validates a token and extracts user information.
    /// </summary>
    /// <param name="token">The token to validate.</param>
    /// <returns>User information if valid, null if invalid or expired.</returns>
    public (Guid UserId, string Username, UserRole Role)? ValidateToken(string token)
    {
        var result = ValidateTokenWithExpiry(token);
        return result.IsValid ? (result.UserId.Value, result.Username!, result.Role.Value) : null;
    }

    /// <summary>
    /// Validates a token and returns detailed expiry information.
    /// </summary>
    /// <param name="token">The token to validate.</param>
    /// <returns>Token validation result with expiry details.</returns>
    public TokenValidationResult ValidateTokenWithExpiry(string token)
    {
        try
        {
            var decryptedData = Decrypt(token);
            var parts = decryptedData.Split(':');

            if (parts.Length != 4)
                return new TokenValidationResult { IsValid = false };

            if (!Guid.TryParse(parts[0], out var userId))
                return new TokenValidationResult { IsValid = false };

            if (!Enum.TryParse<UserRole>(parts[2], out var role))
                return new TokenValidationResult { IsValid = false };

            if (!long.TryParse(parts[3], out var ticks))
                return new TokenValidationResult { IsValid = false };

            var tokenTime = new DateTime(ticks);
            var expiryTime = tokenTime.AddMinutes(_sessionTimeoutMinutes);
            var now = DateTime.UtcNow;
            var isExpired = now > expiryTime;
            var minutesUntilExpiry = (int)(expiryTime - now).TotalMinutes;
            var isExpiringSoon = !isExpired && minutesUntilExpiry <= 5; // Warn when 5 minutes left

            return new TokenValidationResult
            {
                IsValid = !isExpired,
                UserId = userId,
                Username = parts[1],
                Role = role,
                ExpiryTime = expiryTime,
                MinutesUntilExpiry = Math.Max(0, minutesUntilExpiry),
                IsExpiringSoon = isExpiringSoon,
                CanExtend = !isExpired
            };
        }
        catch
        {
            return new TokenValidationResult { IsValid = false };
        }
    }

    /// <summary>
    /// Extends an existing token by creating a new one with updated expiry.
    /// </summary>
    /// <param name="existingToken">The existing token to extend.</param>
    /// <returns>New extended token, or null if extension failed.</returns>
    public string? ExtendToken(string existingToken)
    {
        var validation = ValidateTokenWithExpiry(existingToken);
        if (!validation.IsValid || !validation.CanExtend)
            return null;

        // Create new token with current timestamp (effectively extending it)
        var user = new UserAPI.Models.Entities.User
        {
            Id = validation.UserId!.Value,
            Username = validation.Username!,
            Role = validation.Role!.Value
        };

        return GenerateToken(user);
    }

    private string Encrypt(string plainText)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;

        using var encryptor = aes.CreateEncryptor();
        using var ms = new MemoryStream();
        using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
        using var sw = new StreamWriter(cs);

        sw.Write(plainText);
        sw.Close();

        return Convert.ToBase64String(ms.ToArray());
    }

    private string Decrypt(string cipherText)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;

        using var decryptor = aes.CreateDecryptor();
        using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var sr = new StreamReader(cs);

        return sr.ReadToEnd();
    }
}

/// <summary>
/// Result of token validation with expiry information.
/// </summary>
public class TokenValidationResult
{
    public bool IsValid { get; set; }
    public Guid? UserId { get; set; }
    public string? Username { get; set; }
    public UserRole? Role { get; set; }
    public DateTime? ExpiryTime { get; set; }
    public int MinutesUntilExpiry { get; set; }
    public bool IsExpiringSoon { get; set; }
    public bool CanExtend { get; set; }
}