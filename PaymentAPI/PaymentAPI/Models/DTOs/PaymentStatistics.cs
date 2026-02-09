using PaymentAPI.Models.Entities;

namespace PaymentAPI.Models.DTOs;

/// <summary>
/// Represents payment statistics grouped by card type.
/// </summary>
public class PaymentStatistics
{
    /// <summary>
    /// Gets or sets the card type.
    /// </summary>
    public CardType CardType { get; set; }

    /// <summary>
    /// Gets or sets the total number of transactions for this card type.
    /// </summary>
    public int TotalTransactions { get; set; }

    /// <summary>
    /// Gets or sets the number of valid transactions for this card type.
    /// </summary>
    public int ValidTransactions { get; set; }

    /// <summary>
    /// Gets or sets the number of invalid transactions for this card type.
    /// </summary>
    public int InvalidTransactions { get; set; }

    /// <summary>
    /// Gets or sets the success rate as a percentage (0-100).
    /// </summary>
    public decimal SuccessRate { get; set; }
}