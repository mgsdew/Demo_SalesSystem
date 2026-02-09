namespace UserAPI.Models.DTOs;

/// <summary>
/// DTO for partial user update requests (PATCH operations).
/// All properties are optional - only provided fields will be updated.
/// </summary>
public class UpdateUserDto
{
    /// <summary>
    /// Gets or sets the username (unique identifier for user operations).
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// Gets or sets the user's email address.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the first name of the user.
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Gets or sets the last name of the user.
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// Gets or sets the user's password (only for update).
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the user account is active.
    /// </summary>
    public bool? IsActive { get; set; }
}