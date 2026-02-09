using MassTransit;
using UserAPI.Models.DTOs;
using SalesSystem.Contracts.Messages;
using UserAPI.Services.Interfaces;

namespace UserAPI.Services;

/// <summary>
/// Consumer for handling user authentication requests from PaymentAPI via RabbitMQ.
/// </summary>
public class UserAuthenticationRequestConsumer : IConsumer<UserAuthenticationRequest>
{
    private readonly IUserService _userService;
    private readonly TokenService _tokenService;
    private readonly ILogger<UserAuthenticationRequestConsumer> _logger;

    public UserAuthenticationRequestConsumer(
        IUserService userService,
        TokenService tokenService,
        ILogger<UserAuthenticationRequestConsumer> logger)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Consume(ConsumeContext<UserAuthenticationRequest> context)
    {
        var request = context.Message;
        
        _logger.LogInformation("[DEBUG-CONSUMER] *** RECEIVED UserAuthenticationRequest on user-authentication-queue ***");
        _logger.LogInformation("[DEBUG-CONSUMER] Processing authentication request for user {UserId} with CorrelationId {CorrelationId}",
            request.UserId, request.CorrelationId);

        try
        {
            // Validate token only if provided (if null, token already validated by PaymentAPI middleware)
            if (!string.IsNullOrEmpty(request.Token))
            {
                _logger.LogInformation("[DEBUG-CONSUMER] Token validation requested for user {UserId}", request.UserId);
                var tokenValidation = _tokenService.ValidateToken(request.Token);
                
                if (tokenValidation == null)
                {
                    _logger.LogWarning("[DEBUG-CONSUMER] Invalid token for user {UserId}", request.UserId);
                    await context.RespondAsync(new UserAuthenticationResponse
                    {
                        UserId = request.UserId,
                        IsAuthenticated = false,
                        IsActive = false,
                        Message = "Invalid authentication token",
                        CorrelationId = request.CorrelationId
                    });
                    return;
                }
            }
            else
            {
                _logger.LogInformation("[DEBUG-CONSUMER] Token validation skipped (already validated by middleware) for user {UserId}", request.UserId);
            }

            // Get user from database by username (UserId field now contains username)
            var username = request.UserId; // UserId field contains username
            _logger.LogInformation("[DEBUG-CONSUMER] Looking up user {Username} in database", username);
            var user = await _userService.GetUserByUsernameAsync(username);
            
            if (user == null)
            {
                _logger.LogWarning("[DEBUG-CONSUMER] User {Username} not found in database", username);
                await context.RespondAsync(new UserAuthenticationResponse
                {
                    UserId = username,
                    IsAuthenticated = false,
                    IsActive = false,
                    Message = "User not found",
                    CorrelationId = request.CorrelationId
                });
                return;
            }

            // Check if user is active
            if (!user.IsActive)
            {
                _logger.LogWarning("[DEBUG-CONSUMER] User {Username} account is inactive", username);
                await context.RespondAsync(new UserAuthenticationResponse
                {
                    UserId = username,
                    IsAuthenticated = true, // User found and token valid (if provided)
                    IsActive = false, // But account is inactive
                    Message = "User account is inactive",
                    CorrelationId = request.CorrelationId
                });
                return;
            }

            // Success - user is authenticated and active
            _logger.LogInformation("[DEBUG-CONSUMER] *** RESPONDING: User {Username} authenticated successfully ***", username);
            await context.RespondAsync(new UserAuthenticationResponse
            {
                UserId = username,
                IsAuthenticated = true,
                IsActive = true,
                Message = "User authenticated successfully",
                CorrelationId = request.CorrelationId
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing authentication request for user {UserId}", request.UserId);
            await context.RespondAsync(new UserAuthenticationResponse
            {
                UserId = request.UserId,
                IsAuthenticated = false,
                IsActive = false,
                Message = $"Internal error: {ex.Message}",
                CorrelationId = request.CorrelationId
            });
        }
    }
}
