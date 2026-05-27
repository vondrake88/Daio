using Daio.Models;

namespace Daio.Services;

public interface IQuoteService
{
    Task<bool> SubmitQuoteAsync(string? productId, string productName, decimal quantity, string unit, string? notes, string? guestName = null, string? guestEmail = null);
    Task<List<QuoteRequest>> GetMyQuotesAsync();
    // Admin
    Task<List<QuoteRequest>> GetAllQuotesAsync();
    Task<QuoteRequest?> GetQuoteByIdAsync(string quoteId);
    Task<bool> UpdateStatusAsync(string quoteId, string status);
}
