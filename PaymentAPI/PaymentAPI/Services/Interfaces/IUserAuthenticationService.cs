using MassTransit;
using SalesSystem.Contracts.Messages;

namespace PaymentAPI.Services.Interfaces;

/// <summary>
/// Service for requesting user authentication validation via RabbitMQ.
/// </summary>
public interface IUserAuthenticationService
{
    /// <summary>
    /// Validates user authentication by sending request to UserAPI via RabbitMQ.
    /// </summary>
    /// <param name="userId">User ID to validate.</param>
    /// <param name="token">Authentication token.</param>
    /// <param name="timeout">Request timeout (default: 10 seconds).</param>
    /// <returns>Authentication response from UserAPI.</returns>
    Task<UserAuthenticationResponse> ValidateUserAuthenticationAsync(string userId, string token, TimeSpan? timeout = null);
}
