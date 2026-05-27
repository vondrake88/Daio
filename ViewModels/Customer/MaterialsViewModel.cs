using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class MaterialsViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IProductService _products;
    string _searchText = "";

    public ObservableCollection<Category> Categories { get; } = new();

    public string SearchText
    {
        get => _searchText;
        set { _searchText = value; OnPropertyChanged(); FilterCategories(); }
    }

    public ICommand CategorySelectedCommand { get; }
    public ICommand RefreshCommand { get; }

    private readonly List<Category> _allCategories = new();

    public MaterialsViewModel(INavigationService navigationService, IProductService productService)
    {
        Title = "Materiale";
        _nav = navigationService;
        _products = productService;

        CategorySelectedCommand = new Command<Category>(async c =>
            await _nav.NavigateToAsync("customer/categorydetail", new Dictionary<string, object> { ["CategoryId"] = c.Id }));

        RefreshCommand = new Command(async () => await InitializeAsync());
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            var result = await _products.GetCategoriesAsync();
            _allCategories.Clear();
            _allCategories.AddRange(result);
            FilterCategories();
        }
        finally
        {
            IsBusy = false;
        }
    }

    void FilterCategories()
    {
        Categories.Clear();
        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? _allCategories
            : _allCategories.Where(c => c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                     || c.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
        foreach (var cat in filtered)
            Categories.Add(cat);
    }
}
