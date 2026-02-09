using StackExchange.Redis;
using System.Text.Json;
using PaymentAPI.Services.Interfaces;
using SalesSystem.Contracts.Messages;

namespace PaymentAPI.Services;

/// <summary>
/// Redis-based caching service for user authentication data
/// Reduces load on UserAPI by caching authentication results
/// </summary>
public class UserCacheService : IUserCacheService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<UserCacheService> _logger;
    private readonly TimeSpan _defaultExpiry = TimeSpan.FromMinutes(15); // Cache for 15 minutes

    public UserCacheService(IConnectionMultiplexer redis, ILogger<UserCacheService> logger)
    {
        _redis = redis ?? throw new ArgumentNullException(nameof(redis));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<UserAuthenticationResponse?> GetCachedUserAuthAsync(string userId)
    {
        try
        {
            var db = _redis.GetDatabase();
            var cacheKey = GetCacheKey(userId);
            var cachedValue = await db.StringGetAsync(cacheKey);

            if (cachedValue.IsNullOrEmpty)
            {
                _logger.LogInformation("Cache miss for user {UserId}", userId);
                return null;
            }

            _logger.LogInformation("Cache hit for user {UserId}", userId);
            return JsonSerializer.Deserialize<UserAuthenticationResponse>(cachedValue!);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving cached user auth for {UserId}", userId);
            return null; // Fall back to calling UserAPI
        }
    }

    /// <inheritdoc/>
    public async Task SetCachedUserAuthAsync(string userId, UserAuthenticationResponse response, TimeSpan? expiry = null)
    {
        try
        {
            var db = _redis.GetDatabase();
            var cacheKey = GetCacheKey(userId);
            var serialized = JsonSerializer.Serialize(response);
            
            await db.StringSetAsync(cacheKey, serialized, expiry ?? _defaultExpiry);
            
            _logger.LogInformation("Cached user auth for {UserId} with expiry {Expiry} minutes", 
                userId, (expiry ?? _defaultExpiry).TotalMinutes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error caching user auth for {UserId}", userId);
            // Don't throw - caching is not critical
        }
    }

    /// <inheritdoc/>
    public async Task InvalidateUserCacheAsync(string userId)
    {
        try
        {
            var db = _redis.GetDatabase();
            var cacheKey = GetCacheKey(userId);
            await db.KeyDeleteAsync(cacheKey);
            
            _logger.LogInformation("Invalidated cache for user {UserId}", userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invalidating cache for user {UserId}", userId);
        }
    }

    /// <summary>
    /// Generate consistent cache key for user authentication
    /// </summary>
    private string GetCacheKey(string userId) => $"user:auth:{userId}";
}
