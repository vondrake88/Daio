using System.Security.Claims;
using DaioApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DaioApi.Controllers;

[ApiController]
[Route("api/quotes")]
public class QuoteRequestsController : ControllerBase
{
    private readonly AppDbContext _db;

    public QuoteRequestsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<QuoteDto>> Create([FromBody] QuoteCreateRequest request)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        Guid? customerId = null;
        string customerName;

        if (!string.IsNullOrEmpty(userIdValue) && Guid.TryParse(userIdValue, out var parsedId))
        {
            customerId = parsedId;
            customerName = User.FindFirstValue(ClaimTypes.Name) ?? "Unknown";
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.GuestName))
                return BadRequest(new { message = "GuestName is required for unauthenticated requests." });

            customerName = request.GuestName;
        }

        var now = DateTime.UtcNow;
        var quote = new QuoteRequestEntity
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            CustomerName = customerName,
            ProductId = request.ProductId,
            ProductName = request.ProductName,
            Quantity = request.Quantity,
            Unit = request.Unit,
            Notes = request.Notes,
            Status = QuoteStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.QuoteRequests.Add(quote);
        await _db.SaveChangesAsync();

        var dto = MapToDto(quote);
        return CreatedAtAction(null, new { id = quote.Id }, dto);
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<QuoteDto>>> GetMy()
    {
        var currentUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var quotes = await _db.QuoteRequests
            .Where(q => q.CustomerId == currentUserId)
            .OrderByDescending(q => q.CreatedAt)
            .Select(q => MapToDto(q))
            .ToListAsync();

        return Ok(quotes);
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuoteDto>>> GetAll()
    {
        var quotes = await _db.QuoteRequests
            .OrderByDescending(q => q.CreatedAt)
            .Select(q => MapToDto(q))
            .ToListAsync();

        return Ok(quotes);
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request)
    {
        if (!Enum.TryParse<QuoteStatus>(request.Status, ignoreCase: true, out var newStatus))
            return BadRequest(new { message = $"Invalid status value: {request.Status}." });

        var quote = await _db.QuoteRequests.FindAsync(id);
        if (quote is null)
            return NotFound(new { message = "Quote request not found." });

        quote.Status = newStatus;
        quote.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(MapToDto(quote));
    }

    private static QuoteDto MapToDto(QuoteRequestEntity q) =>
        new(q.Id, q.CustomerName, q.ProductName, q.Quantity, q.Unit, q.Notes, q.Status.ToString(), q.CreatedAt);
}
