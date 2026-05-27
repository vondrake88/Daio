using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Admin;

[QueryProperty(nameof(QuoteId), "QuoteId")]
public class QuoteDetailViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IQuoteService _quotes;

    string _quoteId = "";
    QuoteRequest? _quote;
    string _selectedStatus = "";

    public string QuoteId
    {
        get => _quoteId;
        set { _quoteId = value; OnPropertyChanged(); _ = LoadQuoteAsync(); }
    }

    public QuoteRequest? Quote
    {
        get => _quote;
        set { _quote = value; OnPropertyChanged(); }
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set { _selectedStatus = value; OnPropertyChanged(); }
    }

    public List<string> StatusOptions { get; } = new() { "Pending", "Completed", "Rejected" };

    public ICommand UpdateStatusCommand { get; }
    public ICommand GoBackCommand { get; }

    public QuoteDetailViewModel(INavigationService navigationService, IQuoteService quoteService)
    {
        Title = "Detalii Cerere";
        _nav = navigationService;
        _quotes = quoteService;

        UpdateStatusCommand = new Command(async () =>
        {
            if (Quote == null) return;
            var success = await _quotes.UpdateStatusAsync(_quoteId, SelectedStatus);
            if (success)
            {
                Quote.Status = SelectedStatus;
                await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Actualizat", $"Statusul a fost schimbat în: {SelectedStatus}", "OK");
            }
            else
            {
                await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Eroare", "Nu s-a putut actualiza statusul.", "OK");
            }
        });

        GoBackCommand = new Command(async () => await _nav.GoBackAsync());
    }

    async Task LoadQuoteAsync()
    {
        if (string.IsNullOrEmpty(_quoteId)) return;
        IsBusy = true;
        try
        {
            var quote = await _quotes.GetQuoteByIdAsync(_quoteId);
            if (quote != null)
            {
                Quote = quote;
                SelectedStatus = quote.Status;
                Title = $"Cerere de la {quote.CustomerName}";
            }
            else
            {
                Title = "Cerere negăsită";
            }
        }
        finally { IsBusy = false; }
    }
}
