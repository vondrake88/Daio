using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Admin;

public class CatalogViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IProductService _products;
    string _searchText = "";

    public ObservableCollection<Product> Products { get; } = new();
    private readonly List<Product> _allProducts = new();

    public string SearchText
    {
        get => _searchText;
        set { _searchText = value; OnPropertyChanged(); FilterProducts(); }
    }

    public ICommand AddProductCommand { get; }
    public ICommand EditProductCommand { get; }
    public ICommand DeleteProductCommand { get; }
    public ICommand RefreshCommand { get; }

    public CatalogViewModel(INavigationService navigationService, IProductService productService)
    {
        Title = "Catalog Produse";
        _nav = navigationService;
        _products = productService;

        AddProductCommand = new Command(async () =>
            await _nav.NavigateToAsync("admin/productedit",
                new Dictionary<string, object> { ["ProductId"] = "new" }));

        EditProductCommand = new Command<Product>(async p =>
            await _nav.NavigateToAsync("admin/productedit",
                new Dictionary<string, object> { ["ProductId"] = p.Id }));

        DeleteProductCommand = new Command<Product>(async p =>
        {
            var confirmed = await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
                "Confirmare", $"Ștergeți produsul '{p.Name}'?", "Da", "Nu");
            if (confirmed)
            {
                Products.Remove(p);
                _allProducts.Remove(p);
            }
        });

        RefreshCommand = new Command(async () => await InitializeAsync());
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            var result = await _products.GetAllProductsAsync();
            _allProducts.Clear();
            _allProducts.AddRange(result);
            FilterProducts();
        }
        finally
        {
            IsBusy = false;
        }
    }

    void FilterProducts()
    {
        Products.Clear();
        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? _allProducts
            : _allProducts.Where(p => p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
        foreach (var p in filtered)
            Products.Add(p);
    }
}
