using SalesSystem.Contracts.Messages;

namespace PaymentAPI.Services.Interfaces;

/// <summary>
/// Interface for caching user authentication data in Redis
/// </summary>
public interface IUserCacheService
{
    /// <summary>
    /// Get cached user authentication response
    /// </summary>
    Task<UserAuthenticationResponse?> GetCachedUserAuthAsync(string userId);
    
    /// <summary>
    /// Cache user authentication response for specified duration
    /// </summary>
    Task SetCachedUserAuthAsync(string userId, UserAuthenticationResponse response, TimeSpan? expiry = null);
    
    /// <summary>
    /// Remove user from cache (e.g., when user logs out or is deactivated)
    /// </summary>
    Task InvalidateUserCacheAsync(string userId);
}
