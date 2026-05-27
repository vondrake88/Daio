using Daio.Services;
using Daio.ViewModels.Admin;
using Daio.Views.Admin;
using Daio.Views.Customer;

namespace Daio;

public partial class AdminShell : Shell
{
    readonly IMessageService _messageService;

    public AdminShell(IMessageService messageService)
    {
        _messageService = messageService;
        InitializeComponent();
        RegisterRoutes();

        MessagesViewModel.UnreadCountChanged += count => MainThread.BeginInvokeOnMainThread(() =>
        {
            if (BadgeMessagesLabel is null || BadgeMessages is null) return;
            BadgeMessagesLabel.Text = count.ToString();
            BadgeMessages.IsVisible = count > 0;
        });

        QuoteRequestsViewModel.PendingCountChanged += count => MainThread.BeginInvokeOnMainThread(() =>
        {
            if (BadgeQuotesLabel is null || BadgeQuotes is null) return;
            BadgeQuotesLabel.Text = count.ToString();
            BadgeQuotes.IsVisible = count > 0;
        });
    }

    public async Task RefreshBadgeAsync()
    {
        var messages = await _messageService.GetAllMessagesAsync();
        MessagesViewModel.NotifyUnreadCount(messages.Count(m => !m.IsRead));
    }

    protected override void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);
        foreach (var item in Items)
            Shell.SetFlyoutItemIsVisible(item, true);
    }

    static void RegisterRoutes()
    {
        Routing.RegisterRoute("admin/messagedetail", typeof(MessageDetailPage));
        Routing.RegisterRoute("admin/quotedetail",   typeof(QuoteDetailPage));
        Routing.RegisterRoute("admin/productedit",   typeof(ProductEditPage));
        Routing.RegisterRoute("admin/photoupload",   typeof(PhotoUploadPage));
        Routing.RegisterRoute("admin/promoedit",     typeof(PromoEditPage));
        Routing.RegisterRoute("admin/messages",      typeof(MessagesPage));
        Routing.RegisterRoute("admin/quotes",        typeof(QuoteRequestsPage));
        Routing.RegisterRoute("admin/catalog",       typeof(CatalogPage));
        Routing.RegisterRoute("admin/customers",     typeof(CustomerListPage));

        // Customer pages accessible from admin home
        Routing.RegisterRoute("customer/categorydetail",  typeof(CategoryDetailPage));
        Routing.RegisterRoute("customer/productdetail",   typeof(ProductDetailPage));
        Routing.RegisterRoute("customer/roofcalculator",  typeof(RoofCalculatorPage));
        Routing.RegisterRoute("customer/sheetcalculator", typeof(SheetCalculatorPage));
        Routing.RegisterRoute("customer/quoterequest",    typeof(QuoteRequestPage));
        Routing.RegisterRoute("customer/photofullscreen", typeof(PhotoFullscreenPage));
    }

    async Task NavigateTo(VisualElement item, string route)
    {
        await item.FadeToAsync(0.35, 70);
        await item.FadeToAsync(1.0, 70);
        FlyoutIsPresented = false;
        await GoToAsync($"//{route}");
    }

    async void OnHomeTapped(object sender, TappedEventArgs e)        => await NavigateTo(ItemHome,      "adminhome");
    async void OnDashboardTapped(object sender, TappedEventArgs e)   => await NavigateTo(ItemDashboard, "dashboard");
    async void OnMessagesTapped(object sender, TappedEventArgs e)    => await NavigateTo(ItemMessages,  "messages");
    async void OnQuotesTapped(object sender, TappedEventArgs e)      => await NavigateTo(ItemQuotes,    "quotes");
    async void OnCatalogTapped(object sender, TappedEventArgs e)     => await NavigateTo(ItemCatalog,   "catalog");
    async void OnGalleryTapped(object sender, TappedEventArgs e)     => await NavigateTo(ItemGallery,   "gallerymgmt");
    async void OnPromosTapped(object sender, TappedEventArgs e)      => await NavigateTo(ItemPromos,    "promosmgmt");
    async void OnCustomersTapped(object sender, TappedEventArgs e)   => await NavigateTo(ItemCustomers, "customers");
    async void OnStaffTapped(object sender, TappedEventArgs e)       => await NavigateTo(ItemStaff,     "staff");
    async void OnSettingsTapped(object sender, TappedEventArgs e)    => await NavigateTo(ItemSettings,  "appsettings");
}
