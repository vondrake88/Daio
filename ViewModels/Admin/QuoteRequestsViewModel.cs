using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Admin;

public class QuoteRequestsViewModel : BaseViewModel
{
    public static event Action<int>? PendingCountChanged;
    public static void NotifyPendingCount(int count) => PendingCountChanged?.Invoke(count);

    readonly INavigationService _nav;
    readonly IQuoteService _quotes;
    string _selectedFilter = "Toate";

    public ObservableCollection<QuoteRequest> Requests { get; } = new();
    public List<string> Filters { get; } = new() { "Toate", "Pending", "Completed", "Rejected" };

    public string SelectedFilter
    {
        get => _selectedFilter;
        set { _selectedFilter = value; OnPropertyChanged(); FilterRequests(); }
    }

    public ICommand RequestSelectedCommand { get; }
    public ICommand RefreshCommand { get; }
    bool _isRefreshing;
    public bool IsRefreshing { get => _isRefreshing; set { _isRefreshing = value; OnPropertyChanged(); } }

    private readonly List<QuoteRequest> _allRequests = new();

    public QuoteRequestsViewModel(INavigationService navigationService, IQuoteService quoteService)
    {
        Title = "Cereri Ofertă";
        _nav = navigationService;
        _quotes = quoteService;

        RequestSelectedCommand = new Command<QuoteRequest>(async r =>
            await _nav.NavigateToAsync("admin/quotedetail",
                new Dictionary<string, object> { ["QuoteId"] = r.Id }));

        RefreshCommand = new Command(async () => await InitializeAsync());
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            var result = await _quotes.GetAllQuotesAsync();
            _allRequests.Clear();
            _allRequests.AddRange(result);
            FilterRequests();
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
            NotifyPendingCount(_allRequests.Count(r => r.Status == "Pending"));
        }
    }

    void FilterRequests()
    {
        Requests.Clear();
        var filtered = _selectedFilter == "Toate"
            ? _allRequests
            : _allRequests.Where(r => r.Status == _selectedFilter);
        foreach (var r in filtered)
            Requests.Add(r);
    }
}
