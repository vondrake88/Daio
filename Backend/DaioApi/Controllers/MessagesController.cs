using System.Security.Claims;
using DaioApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DaioApi.Controllers;

[ApiController]
[Route("api/messages")]
public class MessagesController : ControllerBase
{
    private readonly AppDbContext _db;

    public MessagesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<MessageDto>> Create([FromBody] MessageCreateRequest request)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        Guid? senderId = null;

        if (!string.IsNullOrEmpty(userIdValue) && Guid.TryParse(userIdValue, out var parsedId))
            senderId = parsedId;

        var now = DateTime.UtcNow;
        var message = new MessageEntity
        {
            Id = Guid.NewGuid(),
            SenderId = senderId,
            SenderName = request.SenderName,
            SenderEmail = request.SenderEmail,
            Subject = request.Subject,
            Body = request.Body,
            IsRead = false,
            SentAt = now
        };

        _db.Messages.Add(message);
        await _db.SaveChangesAsync();

        var dto = MapToDto(message);
        return CreatedAtAction(null, new { id = message.Id }, dto);
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MessageDto>>> GetAll()
    {
        var messages = await _db.Messages
            .OrderByDescending(m => m.SentAt)
            .Select(m => MapToDto(m))
            .ToListAsync();

        return Ok(messages);
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpPut("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id)
    {
        var message = await _db.Messages.FindAsync(id);
        if (message is null)
            return NotFound(new { message = "Message not found." });

        message.IsRead = true;
        await _db.SaveChangesAsync();

        return Ok(MapToDto(message));
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var message = await _db.Messages.FindAsync(id);
        if (message is null)
            return NotFound(new { message = "Message not found." });

        _db.Messages.Remove(message);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static MessageDto MapToDto(MessageEntity m) =>
        new(m.Id, m.SenderName, m.SenderEmail, m.Subject, m.Body, m.IsRead, m.SentAt);
}
