namespace UserAPI.Models.Messages;

/// <summary>
/// Response message confirming user authentication status.
/// </summary>
public class UserAuthenticationResponse
{
    public string UserId { get; set; } = string.Empty;
    public bool IsAuthenticated { get; set; }
    public bool IsActive { get; set; }
    public string Message { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
}
