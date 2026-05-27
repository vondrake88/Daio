using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class MessageDetailPage : ContentPage
{
    public MessageDetailPage(MessageDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
