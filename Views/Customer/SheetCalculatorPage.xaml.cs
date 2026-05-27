using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class SheetCalculatorPage : ContentPage
{
    readonly SheetCalculatorViewModel _vm;

    public SheetCalculatorPage(SheetCalculatorViewModel viewModel)
    {
        InitializeComponent();
        _vm = viewModel;
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Expose models list to CollectionView (static, no async needed)
        if (_vm.Models.Count == 0)
            foreach (var m in SheetCalculatorViewModel.AllModels)
                _vm.Models.Add(m);
    }
}
