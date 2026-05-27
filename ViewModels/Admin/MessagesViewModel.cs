using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Admin;

public class MessagesViewModel : BaseViewModel
{
    public static event Action<int>? UnreadCountChanged;
    public static void NotifyUnreadCount(int count) => UnreadCountChanged?.Invoke(count);

    readonly INavigationService _nav;
    readonly IMessageService _messages;

    public ObservableCollection<Message> Messages { get; } = new();

    public ICommand MessageSelectedCommand { get; }
    public ICommand RefreshCommand { get; }
    bool _isRefreshing;
    public bool IsRefreshing { get => _isRefreshing; set { _isRefreshing = value; OnPropertyChanged(); } }

    public MessagesViewModel(INavigationService navigationService, IMessageService messageService)
    {
        Title = "Mesaje";
        _nav = navigationService;
        _messages = messageService;

        MessageSelectedCommand = new Command<Message>(async m =>
            await _nav.NavigateToAsync("admin/messagedetail",
                new Dictionary<string, object> { ["MessageId"] = m.Id }));

        RefreshCommand = new Command(async () => await InitializeAsync());
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            var result = await _messages.GetAllMessagesAsync();
            Messages.Clear();
            foreach (var m in result)
                Messages.Add(m);
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
            NotifyUnreadCount(Messages.Count(m => !m.IsRead));
        }
    }
}
