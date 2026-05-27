using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

[QueryProperty(nameof(ProductId), "ProductId")]
public class ProductDetailViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IProductService _products;

    string _productId = "";
    Product? _product;

    public string ProductId
    {
        get => _productId;
        set
        {
            _productId = value;
            OnPropertyChanged();
            _ = InitializeAsync();
        }
    }

    public Product? Product
    {
        get => _product;
        set { _product = value; OnPropertyChanged(); }
    }

    public ICommand AddToFavoritesCommand { get; }
    public ICommand RequestQuoteCommand { get; }

    public ProductDetailViewModel(INavigationService navigationService, IProductService productService)
    {
        Title = "Detalii Produs";
        _nav = navigationService;
        _products = productService;

        AddToFavoritesCommand = new Command(async () =>
        {
            if (Product == null) return;
            if (Product.IsFavorite)
                await _products.RemoveFavoriteAsync(Product.Id);
            else
                await _products.AddFavoriteAsync(Product.Id);

            Product.IsFavorite = !Product.IsFavorite;
            OnPropertyChanged(nameof(Product));
        });

        RequestQuoteCommand = new Command(async () =>
        {
            if (Product != null)
                await _nav.NavigateToAsync("customer/quoterequest",
                    new Dictionary<string, object> { ["ProductId"] = Product.Id });
        });
    }

    public async Task InitializeAsync()
    {
        if (string.IsNullOrEmpty(_productId)) return;

        IsBusy = true;
        try
        {
            var result = await _products.GetProductAsync(_productId);
            Product = result ?? new Product { Name = "Produs necunoscut", Description = "Produsul nu a fost găsit." };
            Title = Product.Name;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
