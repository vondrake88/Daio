using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class QuoteRequestPage : ContentPage
{
    public QuoteRequestPage(QuoteRequestViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
