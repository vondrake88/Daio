using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class ContactPage : ContentPage
{
    public ContactPage(ContactViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
