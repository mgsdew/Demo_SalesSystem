namespace UserAPI.Models.Responses;

/// <summary>
/// Response model for token extension.
/// </summary>
public class TokenExtensionResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? NewToken { get; set; }
    public DateTime? ExpiryTime { get; set; }
    public int MinutesUntilExpiry { get; set; }
}