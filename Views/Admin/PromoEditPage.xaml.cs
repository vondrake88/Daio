using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class PromoEditPage : ContentPage
{
    public PromoEditPage(PromoEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
