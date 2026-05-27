using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class MyRequestsViewModel : BaseViewModel
{
    readonly IQuoteService _quotes;

    public ObservableCollection<QuoteRequest> Requests { get; } = new();

    public ICommand RefreshCommand { get; }
    bool _isRefreshing;
    public bool IsRefreshing { get => _isRefreshing; set { _isRefreshing = value; OnPropertyChanged(); } }

    public MyRequestsViewModel(IQuoteService quoteService)
    {
        Title = "Cererile Mele";
        _quotes = quoteService;
        RefreshCommand = new Command(async () => await InitializeAsync());
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            var result = await _quotes.GetMyQuotesAsync();
            Requests.Clear();
            foreach (var r in result)
                Requests.Add(r);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
