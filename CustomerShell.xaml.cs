using Daio.Views.Customer;

namespace Daio;

public partial class CustomerShell : Shell
{
    public CustomerShell()
    {
        InitializeComponent();
        RegisterRoutes();
    }

    protected override void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);
        foreach (var item in Items)
            Shell.SetFlyoutItemIsVisible(item, true);
    }

    static void RegisterRoutes()
    {
        Routing.RegisterRoute("customer/login",           typeof(LoginPage));
        Routing.RegisterRoute("customer/register",        typeof(RegisterPage));
        Routing.RegisterRoute("customer/categorydetail",  typeof(CategoryDetailPage));
        Routing.RegisterRoute("customer/productdetail",   typeof(ProductDetailPage));
        Routing.RegisterRoute("customer/quoterequest",    typeof(QuoteRequestPage));
        Routing.RegisterRoute("customer/photofullscreen", typeof(PhotoFullscreenPage));
        Routing.RegisterRoute("customer/sendmessage",     typeof(SendMessagePage));
        Routing.RegisterRoute("customer/myquotes",        typeof(MyRequestsPage));
        Routing.RegisterRoute("customer/favorites",       typeof(FavoritesPage));
        Routing.RegisterRoute("customer/promotiondetail", typeof(PromotionDetailPage));
        Routing.RegisterRoute("customer/roofcalculator",   typeof(RoofCalculatorPage));
        Routing.RegisterRoute("customer/sheetcalculator",  typeof(SheetCalculatorPage));
    }
}
