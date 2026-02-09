namespace SalesSystem.Contracts.Messages;

/// <summary>
/// Response message for user authentication validation.
/// </summary>
public class UserAuthenticationResponse
{
    public string UserId { get; set; } = string.Empty;
    public bool IsAuthenticated { get; set; }
    public bool IsActive { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}
