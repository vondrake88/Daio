using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Services;

namespace Daio.ViewModels.Admin;

public class DashboardViewModel : BaseViewModel
{
    readonly IAuthService _auth;
    readonly INavigationService _nav;
    readonly IQuoteService _quotes;
    readonly IMessageService _messages;
    readonly IProductService _products;
    readonly IAdminUserService _users;

    int _pendingQuotes;
    int _unreadMessages;
    int _totalProducts;
    int _totalCustomers;

    public int PendingQuotes    { get => _pendingQuotes;   set { _pendingQuotes   = value; OnPropertyChanged(); } }
    public int UnreadMessages   { get => _unreadMessages;  set { _unreadMessages  = value; OnPropertyChanged(); } }
    public int TotalProducts    { get => _totalProducts;   set { _totalProducts   = value; OnPropertyChanged(); } }
    public int TotalCustomers   { get => _totalCustomers;  set { _totalCustomers  = value; OnPropertyChanged(); } }

    public string AdminName => _auth.CurrentUser?.Name ?? "Administrator";

    public ObservableCollection<ActivityItem> RecentActivity { get; } = new();
    public bool HasActivity => RecentActivity.Count > 0;
    public bool NoActivity  => RecentActivity.Count == 0;

    public ICommand NavigateToQuotesCommand   { get; }
    public ICommand NavigateToMessagesCommand { get; }
    public ICommand NavigateToCatalogCommand  { get; }
    public ICommand NavigateToCustomersCommand { get; }
    public ICommand RefreshCommand { get; }

    public DashboardViewModel(IAuthService authService, INavigationService navigationService,
        IQuoteService quoteService, IMessageService messageService,
        IProductService productService, IAdminUserService adminUserService)
    {
        Title = "Panou de Control";
        _auth     = authService;
        _nav      = navigationService;
        _quotes   = quoteService;
        _messages = messageService;
        _products = productService;
        _users    = adminUserService;

        NavigateToQuotesCommand    = new Command(async () => await _nav.NavigateToAsync("//quotes"));
        NavigateToMessagesCommand  = new Command(async () => await _nav.NavigateToAsync("//messages"));
        NavigateToCatalogCommand   = new Command(async () => await _nav.NavigateToAsync("//catalog"));
        NavigateToCustomersCommand = new Command(async () => await _nav.NavigateToAsync("//customers"));
        RefreshCommand             = new Command(async () => await InitializeAsync());

        _ = InitializeAsync();
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            // Load all in parallel
            var quotesTask    = _quotes.GetAllQuotesAsync();
            var messagesTask  = _messages.GetAllMessagesAsync();
            var productsTask  = _products.GetAllProductsAsync();
            var customersTask = _users.GetCustomersAsync();

            await Task.WhenAll(quotesTask, messagesTask, productsTask, customersTask);

            var quotes    = quotesTask.Result;
            var messages  = messagesTask.Result;
            var products  = productsTask.Result;
            var customers = customersTask.Result;

            // Stats
            PendingQuotes  = quotes.Count(q => q.Status is "Pending" or "InReview");
            UnreadMessages = messages.Count(m => !m.IsRead);
            TotalProducts  = products.Count;
            TotalCustomers = customers.Count;

            // Fire badge events so flyout badges update immediately from dashboard
            MessagesViewModel.NotifyUnreadCount(UnreadMessages);
            QuoteRequestsViewModel.NotifyPendingCount(quotes.Count(q => q.Status == "Pending"));

            // Recent activity — 3 newest quotes + unread messages
            RecentActivity.Clear();

            foreach (var q in quotes.OrderByDescending(q => q.CreatedAt).Take(4))
                RecentActivity.Add(new ActivityItem(
                    $"Cerere de la {q.CustomerName}",
                    q.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                    "quote"));

            foreach (var m in messages.Where(m => !m.IsRead).OrderByDescending(m => m.SentAt).Take(3))
                RecentActivity.Add(new ActivityItem(
                    $"Mesaj de la {m.SenderName}: {m.Subject}",
                    m.SentAt.ToString("dd.MM.yyyy HH:mm"),
                    "message"));

            OnPropertyChanged(nameof(HasActivity));
            OnPropertyChanged(nameof(NoActivity));
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public class ActivityItem
{
    public string Text      { get; }
    public string TimeLabel { get; }
    public string Type      { get; }  // "quote" | "message"

    public ActivityItem(string text, string timeLabel, string type)
    {
        Text      = text;
        TimeLabel = timeLabel;
        Type      = type;
    }
}
