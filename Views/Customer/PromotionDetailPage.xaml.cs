using Daio.ViewModels.Customer;

namespace Daio.Views.Customer;

public partial class PromotionDetailPage : ContentPage
{
    public PromotionDetailPage(PromotionDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
