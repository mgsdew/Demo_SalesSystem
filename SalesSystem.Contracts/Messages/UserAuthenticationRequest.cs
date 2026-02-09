namespace SalesSystem.Contracts.Messages;

/// <summary>
/// Message for requesting user authentication validation.
/// </summary>
public class UserAuthenticationRequest
{
    public string UserId { get; set; } = string.Empty;
    public string? Token { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}
