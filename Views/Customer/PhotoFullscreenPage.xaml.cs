using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class PhotoFullscreenPage : ContentPage
{
    public PhotoFullscreenPage(PhotoFullscreenViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
