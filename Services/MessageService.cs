using Daio.Models;

namespace Daio.Services;

public class MessageService : IMessageService
{
    private readonly ApiClient _api;
    // Tracks IDs marked read this session so mock/stale API data doesn't reset the badge
    private readonly HashSet<string> _localReadIds = new();

    public MessageService(ApiClient apiClient) => _api = apiClient;

    public async Task<bool> SendMessageAsync(string senderName, string senderEmail, string subject, string body)
    {
        return await _api.PostNoContentAsync("api/messages", new
        {
            senderName,
            senderEmail,
            subject,
            body
        });
    }

    public async Task<List<Message>> GetAllMessagesAsync()
    {
        var dtos = await _api.GetAsync<List<ApiMessageDto>>("api/messages");
        var messages = dtos?.Select(MapMessage).ToList() ?? new List<Message>();

        // Apply local read state on top of whatever API/mock returned
        foreach (var msg in messages.Where(m => _localReadIds.Contains(m.Id)))
            msg.IsRead = true;

        return messages;
    }

    public async Task<Message?> GetMessageAsync(string messageId)
    {
        var all = await GetAllMessagesAsync();
        return all.FirstOrDefault(m => m.Id == messageId);
    }

    public async Task<bool> MarkReadAsync(string messageId)
    {
        _localReadIds.Add(messageId);
        // API endpoint is [HttpPut("{id:guid}/read")], not HttpPost
        return await _api.PutNoContentAsync($"api/messages/{messageId}/read");
    }

    public async Task<bool> DeleteMessageAsync(string messageId)
    {
        return await _api.DeleteAsync($"api/messages/{messageId}");
    }

    private static Message MapMessage(ApiMessageDto dto) => new()
    {
        Id = dto.Id,
        SenderName = dto.SenderName,
        SenderEmail = dto.SenderEmail,
        Subject = dto.Subject,
        Body = dto.Body,
        IsRead = dto.IsRead,
        SentAt = dto.SentAt,
    };
}
