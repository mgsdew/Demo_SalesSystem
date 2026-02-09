namespace PaymentAPI.Models.Responses;

/// <summary>
/// Response model for token validation.
/// </summary>
public class TokenValidationResponse
{
    public bool IsValid { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime? ExpiryTime { get; set; }
    public int MinutesUntilExpiry { get; set; }
    public bool IsExpiringSoon { get; set; }
    public bool CanExtend { get; set; }
}