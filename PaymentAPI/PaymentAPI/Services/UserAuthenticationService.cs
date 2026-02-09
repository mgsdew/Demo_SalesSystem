using MassTransit;
using SalesSystem.Contracts.Messages;
using PaymentAPI.Services.Interfaces;

namespace PaymentAPI.Services;

/// <summary>
/// Service for requesting user authentication validation via RabbitMQ using MassTransit Request/Response pattern.
/// </summary>
public class UserAuthenticationService : IUserAuthenticationService
{
    private readonly IBus _bus;
    private readonly ILogger<UserAuthenticationService> _logger;

    public UserAuthenticationService(
        IBus bus,
        ILogger<UserAuthenticationService> logger)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<UserAuthenticationResponse> ValidateUserAuthenticationAsync(
        string userId, 
        string? token, 
        TimeSpan? timeout = null)
    {
        _logger.LogInformation("[DEBUG-START] ValidateUserAuthenticationAsync called for user {UserId}", userId);
        
        try
        {
            var request = new UserAuthenticationRequest
            {
                UserId = userId,
                Token = token,
                CorrelationId = Guid.NewGuid().ToString()
            };

            _logger.LogInformation("Requesting authentication validation for user {UserId} with CorrelationId {CorrelationId}", 
                userId, request.CorrelationId);

            var requestTimeout = timeout ?? TimeSpan.FromSeconds(30);
            _logger.LogInformation("[DEBUG] About to send UserAuthenticationRequest with timeout {Timeout}ms", requestTimeout.TotalMilliseconds);

            _logger.LogInformation("[DEBUG] Sending UserAuthenticationRequest using GetResponse");
            
            // Use Publish and response pattern - let MassTransit handle routing
            var responseTask = _bus.Request<UserAuthenticationRequest, UserAuthenticationResponse>(
                request,
                CancellationToken.None,
                requestTimeout);
            
            var response = await responseTask;
            
            _logger.LogInformation("[DEBUG] Successfully received response from UserAPI");
            _logger.LogInformation("Received authentication response for user {UserId} with CorrelationId {CorrelationId}. IsAuthenticated: {IsAuthenticated}",
                userId, request.CorrelationId, response.Message.IsAuthenticated);
            
            return response.Message;
        }
        catch (RequestTimeoutException ex)
        {
            _logger.LogError("[DEBUG] Request timeout - Message was sent but no response received from UserAPI within timeout period");
            _logger.LogError(ex, "Authentication service request timed out for user {UserId}.", userId);
            return new UserAuthenticationResponse
            {
                IsAuthenticated = false,
                Message = "Authentication failed: Authentication service timeout"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred while validating user authentication for {UserId}.", userId);
            return new UserAuthenticationResponse
            {
                IsAuthenticated = false,
                Message = "Authentication failed: An unexpected error occurred."
            };
        }
    }
}
