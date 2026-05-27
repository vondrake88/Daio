using Daio.ViewModels.Admin;

namespace Daio.Views.Admin;

public partial class PhotoUploadPage : ContentPage
{
    public PhotoUploadPage(PhotoUploadViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
