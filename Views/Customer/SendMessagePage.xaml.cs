using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class SendMessagePage : ContentPage
{
    public SendMessagePage(SendMessageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
