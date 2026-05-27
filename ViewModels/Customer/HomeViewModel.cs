using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class HomeViewModel : BaseViewModel
{
    readonly IAuthService _auth;
    readonly INavigationService _nav;
    readonly IProductService _products;

    string _greeting = "";
    public string Greeting { get => _greeting; set { _greeting = value; OnPropertyChanged(); } }

    public ObservableCollection<Category> FeaturedCategories { get; } = new();

    public ICommand CategorySelectedCommand   { get; }
    public ICommand RefreshCommand            { get; }
    public ICommand OpenCalculatorCommand     { get; }
    public ICommand OpenSheetCalculatorCommand { get; }

    public HomeViewModel(IAuthService authService, INavigationService navigationService, IProductService productService)
    {
        Title = "Acasă";
        _auth = authService;
        _nav = navigationService;
        _products = productService;

        CategorySelectedCommand = new Command<Category>(async c =>
            await _nav.NavigateToAsync("customer/categorydetail", new Dictionary<string, object>
            {
                ["CategoryId"]   = c.Id,
                ["CategoryName"] = c.Name
            }));

        RefreshCommand = new Command(async () => await InitializeAsync());

        OpenCalculatorCommand = new Command(async () =>
            await _nav.NavigateToAsync("customer/roofcalculator"));

        OpenSheetCalculatorCommand = new Command(async () =>
            await _nav.NavigateToAsync("customer/sheetcalculator"));
    }

    public async Task InitializeAsync()
    {
        Greeting = _auth.IsAuthenticated
            ? $"Bun venit, {_auth.CurrentUser!.Name}!"
            : "Bun venit la Daio Construct!";

        IsBusy = true;
        try
        {
            var categories = await _products.GetCategoriesAsync();
            FeaturedCategories.Clear();
            foreach (var cat in categories)
                FeaturedCategories.Add(cat);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
