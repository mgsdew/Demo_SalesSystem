using PaymentAPI.Models.Entities;
using PaymentAPI.Models.DTOs;

namespace PaymentAPI.Repositories.Interfaces;

/// <summary>
/// Interface for card payment repository operations.
/// </summary>
public interface ICardPaymentRepository
{
    /// <summary>
    /// Saves a card payment validation record asynchronously.
    /// </summary>
    /// <param name="cardPayment">The card payment entity to save.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the saved card payment entity.</returns>
    Task<CardPayment> SaveAsync(CardPayment cardPayment, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a card payment validation record by ID asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the card payment record.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the card payment entity if found; otherwise, null.</returns>
    Task<CardPayment?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all card payment validation records asynchronously.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a collection of card payment entities.</returns>
    Task<IEnumerable<CardPayment>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a card payment validation record by ID asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the card payment record to delete.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result indicates whether the deletion was successful.</returns>
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes card payment validation records by card number asynchronously.
    /// </summary>
    /// <param name="cardNumber">The card number to delete records for.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result indicates whether any records were deleted.</returns>
    Task<bool> DeleteByCardNumberAsync(string cardNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets payment statistics for a date range asynchronously.
    /// </summary>
    /// <param name="startDate">The start date for the statistics. If null, defaults to 30 days ago.</param>
    /// <param name="endDate">The end date for the statistics. If null, defaults to current date.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains payment statistics grouped by card type.</returns>
    Task<IEnumerable<PaymentStatistics>> GetPaymentStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets recent payment records asynchronously.
    /// </summary>
    /// <param name="topN">The number of recent records to retrieve. Default is 100.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains recent payment records.</returns>
    Task<IEnumerable<CardPayment>> GetRecentPaymentsAsync(int topN = 100, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes old payment records asynchronously.
    /// </summary>
    /// <param name="daysToKeep">The number of days of records to keep. Default is 90 days.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the number of records deleted.</returns>
    Task<int> DeleteOldPaymentsAsync(int daysToKeep = 90, CancellationToken cancellationToken = default);
}
