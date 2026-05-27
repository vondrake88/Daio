using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

[QueryProperty(nameof(ProductId), "ProductId")]
public class QuoteRequestViewModel : BaseViewModel
{
    readonly IAuthService _auth;
    readonly INavigationService _nav;
    readonly IQuoteService _quotes;
    readonly IProductService _products;

    string _productId = "";
    string _productName = "";
    decimal _quantity = 1;
    string _selectedUnit = "";
    string _notes = "";
    bool _submitted;

    public string ProductId
    {
        get => _productId;
        set { _productId = value; OnPropertyChanged(); _ = LoadProductAsync(); }
    }

    public string ProductName { get => _productName; set { _productName = value; OnPropertyChanged(); } }
    public decimal Quantity { get => _quantity; set { _quantity = value; OnPropertyChanged(); } }
    public string SelectedUnit { get => _selectedUnit; set { _selectedUnit = value; OnPropertyChanged(); } }
    public string Notes { get => _notes; set { _notes = value; OnPropertyChanged(); } }
    public bool Submitted { get => _submitted; set { _submitted = value; OnPropertyChanged(); } }

    public List<string> Units { get; } = new() { "buc", "ml", "mp", "mc", "kg", "to", "sac", "bidon", "găleată" };

    public ICommand SubmitCommand { get; }

    public QuoteRequestViewModel(IAuthService authService, INavigationService navigationService,
        IQuoteService quoteService, IProductService productService)
    {
        Title = "Cerere Ofertă";
        _auth = authService;
        _nav = navigationService;
        _quotes = quoteService;
        _products = productService;

        SubmitCommand = new Command(async () => await SubmitAsync(), () => !IsBusy);
    }

    async Task LoadProductAsync()
    {
        if (string.IsNullOrEmpty(_productId)) return;
        var product = await _products.GetProductAsync(_productId);
        if (product != null)
        {
            ProductName = product.Name;
            SelectedUnit = product.Unit;
        }
    }

    async Task SubmitAsync()
    {
        if (Quantity <= 0)
        {
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Eroare", "Introduceți o cantitate validă.", "OK");
            return;
        }

        IsBusy = true;
        try
        {
            await Task.Delay(500); // brief UI feedback moment

            string? guestName = _auth.IsAuthenticated ? null : null;
            string? guestEmail = _auth.IsAuthenticated ? null : null;

            var success = await _quotes.SubmitQuoteAsync(
                string.IsNullOrEmpty(_productId) ? null : _productId,
                ProductName,
                Quantity,
                SelectedUnit,
                Notes,
                guestName,
                guestEmail);

            if (success)
            {
                Submitted = true;
                await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Succes", "Cererea de ofertă a fost trimisă!", "OK");
                await _nav.GoBackAsync();
            }
            else
            {
                await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Eroare", "Nu s-a putut trimite cererea. Încercați din nou.", "OK");
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
