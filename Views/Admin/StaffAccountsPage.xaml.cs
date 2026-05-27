using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class StaffAccountsPage : ContentPage
{
    public StaffAccountsPage(StaffAccountsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
