using Daio.Models;

namespace Daio.Services;

public class QuoteService : IQuoteService
{
    private readonly ApiClient _api;

    public QuoteService(ApiClient apiClient) => _api = apiClient;

    public async Task<bool> SubmitQuoteAsync(string? productId, string productName, decimal quantity, string unit, string? notes, string? guestName = null, string? guestEmail = null)
    {
        return await _api.PostNoContentAsync("api/quotes", new
        {
            productId,
            productName,
            quantity,
            unit,
            notes,
            guestName,
            guestEmail
        });
    }

    public async Task<List<QuoteRequest>> GetMyQuotesAsync()
    {
        var dtos = await _api.GetAsync<List<ApiQuoteDto>>("api/quotes/my");
        if (dtos == null) return new List<QuoteRequest>();
        return dtos.Select(MapQuote).ToList();
    }

    public async Task<List<QuoteRequest>> GetAllQuotesAsync()
    {
        var dtos = await _api.GetAsync<List<ApiQuoteDto>>("api/quotes");
        if (dtos == null) return new List<QuoteRequest>();
        return dtos.Select(MapQuote).ToList();
    }

    public async Task<QuoteRequest?> GetQuoteByIdAsync(string quoteId)
    {
        // Try direct endpoint first; fall back to list-and-filter
        var dto = await _api.GetAsync<ApiQuoteDto>($"api/quotes/{quoteId}");
        if (dto != null) return MapQuote(dto);

        var all = await GetAllQuotesAsync();
        return all.FirstOrDefault(q => q.Id == quoteId);
    }

    public async Task<bool> UpdateStatusAsync(string quoteId, string status)
    {
        // API endpoint is [HttpPut("{id:guid}/status")], not POST
        return await _api.PutNoContentAsync($"api/quotes/{quoteId}/status",
            new { status });
    }

    private static QuoteRequest MapQuote(ApiQuoteDto dto) => new()
    {
        Id = dto.Id,
        CustomerName = dto.CustomerName,
        ProductName = dto.ProductName,
        Quantity = dto.Quantity,
        Unit = dto.Unit,
        Notes = dto.Notes ?? "",
        Status = dto.Status,
        CreatedAt = dto.CreatedAt,
    };
}
