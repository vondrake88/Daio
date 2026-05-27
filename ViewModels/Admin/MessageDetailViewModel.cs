using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Admin;

[QueryProperty(nameof(MessageId), "MessageId")]
public class MessageDetailViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IMessageService _messages;

    string _messageId = "";
    Message? _message;

    public string MessageId
    {
        get => _messageId;
        set { _messageId = value; OnPropertyChanged(); _ = LoadMessageAsync(); }
    }

    public Message? Message
    {
        get => _message;
        set { _message = value; OnPropertyChanged(); }
    }

    public ICommand ReplyCommand  { get; }
    public ICommand DeleteCommand { get; }
    public ICommand GoBackCommand { get; }

    public MessageDetailViewModel(INavigationService navigationService, IMessageService messageService)
    {
        Title = "Detalii Mesaj";
        _nav      = navigationService;
        _messages = messageService;

        ReplyCommand = new Command(async () =>
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
                "Răspuns", "Funcție de răspuns în dezvoltare.", "OK"));

        GoBackCommand = new Command(async () => await _nav.GoBackAsync());

        DeleteCommand = new Command(async () => await DeleteAsync());
    }

    async Task LoadMessageAsync()
    {
        if (string.IsNullOrEmpty(_messageId)) return;
        IsBusy = true;
        try
        {
            var msg = await _messages.GetMessageAsync(_messageId);
            Message = msg ?? new Message { Subject = "Mesaj negăsit" };
            Title   = Message.Subject;

            if (msg != null && !msg.IsRead)
            {
                await _messages.MarkReadAsync(_messageId);
                var all = await _messages.GetAllMessagesAsync();
                MessagesViewModel.NotifyUnreadCount(all.Count(m => !m.IsRead));
            }
        }
        finally { IsBusy = false; }
    }

    async Task DeleteAsync()
    {
        var page = Application.Current!.Windows[0].Page!;
        bool confirmed = await page.DisplayAlertAsync(
            "Șterge mesaj",
            "Ești sigur că vrei să ștergi acest mesaj? Acțiunea este ireversibilă.",
            "Șterge", "Anulează");

        if (!confirmed) return;

        IsBusy = true;
        try
        {
            var ok = await _messages.DeleteMessageAsync(_messageId);
            if (ok)
            {
                // Refresh badge
                var all = await _messages.GetAllMessagesAsync();
                MessagesViewModel.NotifyUnreadCount(all.Count(m => !m.IsRead));
                await _nav.GoBackAsync();
            }
            else
            {
                await page.DisplayAlertAsync("Eroare", "Nu s-a putut șterge mesajul.", "OK");
            }
        }
        finally { IsBusy = false; }
    }
}
