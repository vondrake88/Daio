using Daio.Models;

namespace Daio.Services;

public interface IMessageService
{
    Task<bool> SendMessageAsync(string senderName, string senderEmail, string subject, string body);
    Task<List<Message>> GetAllMessagesAsync();
    Task<Message?> GetMessageAsync(string messageId);
    Task<bool> MarkReadAsync(string messageId);
    Task<bool> DeleteMessageAsync(string messageId);
}
