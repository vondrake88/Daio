using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class QuoteDetailPage : ContentPage
{
    public QuoteDetailPage(QuoteDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
