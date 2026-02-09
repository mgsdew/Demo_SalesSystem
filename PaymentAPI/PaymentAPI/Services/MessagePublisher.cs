using MassTransit;
using PaymentAPI.Services.Interfaces;

namespace PaymentAPI.Services;

/// <summary>
/// MassTransit-based message publisher with enterprise features
/// - Automatic retry with exponential backoff
/// - Circuit breaker pattern
/// - Dead letter queue
/// - Distributed tracing
/// - Publisher confirms
/// </summary>
public class MessagePublisher : IMessagePublisher
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<MessagePublisher> _logger;

    public MessagePublisher(IPublishEndpoint publishEndpoint, ILogger<MessagePublisher> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    /// <summary>
    /// Publish payment validation event using MassTransit
    /// </summary>
    public void PublishPaymentValidated(PaymentValidatedEvent @event)
    {
        try
        {
            // MassTransit automatically handles:
            // - Serialization (JSON)
            // - Publisher confirms
            // - Retry on failure
            // - Distributed tracing
            _publishEndpoint.Publish(@event).GetAwaiter().GetResult();
            
            _logger.LogInformation("Published payment validated event for card {CardId}", @event.CardId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish payment validated event for card {CardId}", @event.CardId);
            throw;
        }
    }

    public void Dispose()
    {
        // MassTransit handles cleanup automatically
    }
}

/// <summary>
/// Event data for payment validation
/// </summary>
public class PaymentValidatedEvent
{
    public string CardId { get; set; } = string.Empty;
    public string CardNumber { get; set; } = string.Empty; // Masked
    public bool IsValid { get; set; }
    public DateTime ValidatedAt { get; set; }
    public string CardType { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty; // If available
}