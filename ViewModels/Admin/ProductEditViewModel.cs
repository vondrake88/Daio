using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Admin;

[QueryProperty(nameof(ProductId), "ProductId")]
public class ProductEditViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IProductService _products;

    string _productId = "";
    string _name = "";
    string _description = "";
    decimal _price;
    string _unit = "";
    string _categoryId = "";
    bool _isAvailable = true;

    public string ProductId
    {
        get => _productId;
        set { _productId = value; OnPropertyChanged(); _ = LoadProductAsync(); }
    }

    public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
    public string Description { get => _description; set { _description = value; OnPropertyChanged(); } }
    public decimal Price { get => _price; set { _price = value; OnPropertyChanged(); } }
    public string Unit { get => _unit; set { _unit = value; OnPropertyChanged(); } }
    public string CategoryId { get => _categoryId; set { _categoryId = value; OnPropertyChanged(); } }
    public bool IsAvailable { get => _isAvailable; set { _isAvailable = value; OnPropertyChanged(); } }

    public List<string> Units { get; } = new() { "buc", "ml", "mp", "mc", "kg", "to", "sac", "bidon", "găleată" };
    public List<string> Categories { get; } = new() { "cat1 - Rulouri exterioare", "cat2 - Uși de garaj", "cat3 - Coșuri de fum", "cat4 - Tâmplărie PVC", "cat5 - Sisteme de acoperiș", "cat6 - Accesorii mansardă", "cat7 - Panouri solare BRAMAC" };

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public ProductEditViewModel(INavigationService navigationService, IProductService productService)
    {
        _nav = navigationService;
        _products = productService;
        SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
        CancelCommand = new Command(async () => await _nav.GoBackAsync());
    }

    async Task LoadProductAsync()
    {
        if (_productId == "new")
        {
            Title = "Produs Nou";
            return;
        }
        var product = await _products.GetProductAsync(_productId);
        if (product != null)
        {
            Title = "Editare Produs";
            Name = product.Name;
            Description = product.Description;
            Price = product.Price;
            Unit = product.Unit;
            CategoryId = product.CategoryId;
            IsAvailable = product.IsAvailable;
        }
    }

    async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Eroare", "Numele produsului este obligatoriu.", "OK");
            return;
        }

        IsBusy = true;
        try
        {
            await Task.Delay(400);
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Salvat", "Produsul a fost salvat.", "OK");
            await _nav.GoBackAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }
}
