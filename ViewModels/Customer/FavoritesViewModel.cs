using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class FavoritesViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IProductService _products;

    public ObservableCollection<Product> FavoriteProducts { get; } = new();

    public ICommand ProductSelectedCommand { get; }
    public ICommand RemoveFavoriteCommand { get; }
    public ICommand RefreshCommand { get; }

    public FavoritesViewModel(INavigationService navigationService, IProductService productService)
    {
        Title = "Favorite";
        _nav = navigationService;
        _products = productService;

        ProductSelectedCommand = new Command<Product>(async p =>
            await _nav.NavigateToAsync("customer/productdetail",
                new Dictionary<string, object> { ["ProductId"] = p.Id }));

        RemoveFavoriteCommand = new Command<Product>(async p =>
        {
            await _products.RemoveFavoriteAsync(p.Id);
            FavoriteProducts.Remove(p);
        });

        RefreshCommand = new Command(async () => await InitializeAsync());
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            var result = await _products.GetFavoritesAsync();
            FavoriteProducts.Clear();
            foreach (var p in result)
                FavoriteProducts.Add(p);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
