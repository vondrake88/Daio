using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Customer;

[QueryProperty(nameof(CategoryId),   "CategoryId")]
[QueryProperty(nameof(CategoryName), "CategoryName")]
public class CategoryDetailViewModel : BaseViewModel
{
    readonly INavigationService _nav;
    readonly IProductService _products;

    // All products loaded from API (unfiltered)
    readonly List<Product> _allProducts = new();

    string _categoryId   = "";
    string _categoryName = "";

    public string CategoryId
    {
        get => _categoryId;
        set { _categoryId = value; OnPropertyChanged(); _ = InitializeAsync(); }
    }

    public string CategoryName
    {
        get => _categoryName;
        set { _categoryName = value; OnPropertyChanged(); Title = value; LoadSubcategories(); }
    }

    // Subcategory chips
    public ObservableCollection<string> Subcategories { get; } = new();

    string _selectedSubcategory = "Toate";
    public string SelectedSubcategory
    {
        get => _selectedSubcategory;
        set { _selectedSubcategory = value; OnPropertyChanged(); ApplyFilter(); }
    }

    // Filtered products shown in the list
    public ObservableCollection<Product> Products { get; } = new();

    public ICommand ProductSelectedCommand   { get; }
    public ICommand RefreshCommand           { get; }
    public ICommand SelectSubcategoryCommand { get; }

    // Static subcategory definitions per category (matched by name contains, case-insensitive)
    static readonly (string Key, string[] Subs)[] SubcategoryMap =
    [
        // Categoria principală Bilka — toate subcategoriile
        ("Sisteme",   new[] { "Toate", "Țiglă Metalică", "Sistem Pluvial",
                               "Accesorii Sistem Pluvial", "Accesorii Țiglă Metalică", "Accesorii Auxiliare" }),
        ("Acoperiș",  new[] { "Toate", "Țiglă Metalică", "Sistem Pluvial",
                               "Accesorii Sistem Pluvial", "Accesorii Țiglă Metalică", "Accesorii Auxiliare" }),
        // Categorii individuale
        ("Țiglă",     new[] { "Toate", "Tip Țiglă", "Retro Panel", "Tablă T/S" }),
        ("Tigla",     new[] { "Toate", "Tip Țiglă", "Retro Panel", "Tablă T/S" }),
        ("Tablă",     new[] { "Toate", "Tablă Cutată", "Tablă Fluită" }),
        ("Tabla",     new[] { "Toate", "Tablă Cutată", "Tablă Fluită" }),
        ("Pluvial",   new[] { "Toate", "Sistem Pluvial", "Accesorii Sistem Pluvial" }),
        ("Accesorii", new[] { "Toate", "Accesorii Țiglă Metalică", "Accesorii Retro Panel", "Accesorii Auxiliare" }),
        ("Folie",     new[] { "Toate", "Folie Difuzie", "Folie Termoreflexivă" }),
        ("Folii",     new[] { "Toate", "Folie Difuzie", "Folie Termoreflexivă" }),
        ("Membrane",  new[] { "Toate", "Folie Difuzie", "Folie Termoreflexivă" }),
    ];

    public CategoryDetailViewModel(INavigationService navigationService, IProductService productService)
    {
        _nav = navigationService;
        _products = productService;

        ProductSelectedCommand = new Command<Product>(async p =>
            await _nav.NavigateToAsync("customer/productdetail",
                new Dictionary<string, object> { ["ProductId"] = p.Id }));

        RefreshCommand = new Command(async () => await InitializeAsync());

        SelectSubcategoryCommand = new Command<string>(sub =>
        {
            if (sub != null) SelectedSubcategory = sub;
        });

        // Default chips
        Subcategories.Add("Toate");
    }

    void LoadSubcategories()
    {
        Subcategories.Clear();
        var match = SubcategoryMap.FirstOrDefault(m =>
            _categoryName.Contains(m.Key, StringComparison.OrdinalIgnoreCase));
        var subs = match.Subs ?? new[] { "Toate" };
        foreach (var s in subs) Subcategories.Add(s);
        _selectedSubcategory = "Toate";
        OnPropertyChanged(nameof(SelectedSubcategory));
    }

    public async Task InitializeAsync()
    {
        if (string.IsNullOrEmpty(_categoryId)) return;
        IsBusy = true;
        try
        {
            var result = await _products.GetProductsByCategoryAsync(_categoryId);
            _allProducts.Clear();
            _allProducts.AddRange(result);
            ApplyFilter();
        }
        finally { IsBusy = false; }
    }

    void ApplyFilter()
    {
        Products.Clear();
        var filtered = _selectedSubcategory == "Toate"
            ? _allProducts
            : _allProducts.Where(p =>
                (!string.IsNullOrEmpty(p.Subcategory) && p.Subcategory == _selectedSubcategory)
                || (string.IsNullOrEmpty(p.Subcategory) && _selectedSubcategory == "Toate"))
              .ToList();
        foreach (var p in filtered) Products.Add(p);
    }
}
