namespace PaymentAPI.Models.Messages;

/// <summary>
/// Message for requesting user authentication validation from UserAPI.
/// </summary>
public class UserAuthenticationRequest
{
    public string UserId { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = Guid.NewGuid().ToString();
}
