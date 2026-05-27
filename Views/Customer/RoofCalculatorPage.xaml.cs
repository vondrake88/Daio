using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class RoofCalculatorPage : ContentPage
{
    readonly RoofCalculatorViewModel _vm;

    public RoofCalculatorPage(RoofCalculatorViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Pre-fill name/phone if user is logged in (optional future enhancement)
    }
}
