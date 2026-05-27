using Microsoft.Extensions.Logging;
using Daio.Services;
using Daio.ViewModels;
using Daio.ViewModels.Customer;
using Daio.ViewModels.Admin;
using Daio.Views;
using Daio.Views.Customer;
using Daio.Views.Admin;

namespace Daio;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // ApiClient with its own HttpClient — avoids Microsoft.Extensions.Http conflicts
        builder.Services.AddSingleton<ApiClient>(_ =>
        {
            var http = new HttpClient
            {
                BaseAddress = new Uri(AppConfig.ApiBaseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
            return new ApiClient(http);
        });

        // Core services
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();

        // Domain services
        builder.Services.AddSingleton<IProductService, ProductService>();
        builder.Services.AddSingleton<IQuoteService, QuoteService>();
        builder.Services.AddSingleton<IMessageService, MessageService>();
        builder.Services.AddSingleton<IGalleryService, GalleryService>();
        builder.Services.AddSingleton<IPromotionService, PromotionService>();
        builder.Services.AddSingleton<IAdminUserService, AdminUserService>();

        // Shells
        builder.Services.AddSingleton<CustomerShell>();
        builder.Services.AddSingleton<AdminShell>();

        // Customer ViewModels
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<MaterialsViewModel>();
        builder.Services.AddTransient<CategoryDetailViewModel>();
        builder.Services.AddTransient<ProductDetailViewModel>();
        builder.Services.AddTransient<QuoteRequestViewModel>();
        builder.Services.AddTransient<GalleryViewModel>();
        builder.Services.AddTransient<PhotoFullscreenViewModel>();
        builder.Services.AddTransient<ContactViewModel>();
        builder.Services.AddTransient<SendMessageViewModel>();
        builder.Services.AddTransient<PromotionsViewModel>();
        builder.Services.AddTransient<PromotionDetailViewModel>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<MyRequestsViewModel>();
        builder.Services.AddTransient<FavoritesViewModel>();
        builder.Services.AddTransient<AccountViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();

        // Admin ViewModels
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<MessagesViewModel>();
        builder.Services.AddTransient<MessageDetailViewModel>();
        builder.Services.AddTransient<QuoteRequestsViewModel>();
        builder.Services.AddTransient<QuoteDetailViewModel>();
        builder.Services.AddTransient<CatalogViewModel>();
        builder.Services.AddTransient<ProductEditViewModel>();
        builder.Services.AddTransient<GalleryManagementViewModel>();
        builder.Services.AddTransient<PhotoUploadViewModel>();
        builder.Services.AddTransient<PromotionsManagementViewModel>();
        builder.Services.AddTransient<PromoEditViewModel>();
        builder.Services.AddTransient<CustomerListViewModel>();
        builder.Services.AddTransient<StaffAccountsViewModel>();
        builder.Services.AddTransient<RoofCalculatorViewModel>();
        builder.Services.AddTransient<SheetCalculatorViewModel>();
        builder.Services.AddTransient<AppSettingsViewModel>();

        // Customer Pages
        builder.Services.AddTransient<SplashPage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<MaterialsPage>();
        builder.Services.AddTransient<CategoryDetailPage>();
        builder.Services.AddTransient<ProductDetailPage>();
        builder.Services.AddTransient<QuoteRequestPage>();
        builder.Services.AddTransient<GalleryPage>();
        builder.Services.AddTransient<PhotoFullscreenPage>();
        builder.Services.AddTransient<ContactPage>();
        builder.Services.AddTransient<SendMessagePage>();
        builder.Services.AddTransient<PromotionsPage>();
        builder.Services.AddTransient<PromotionDetailPage>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<MyRequestsPage>();
        builder.Services.AddTransient<FavoritesPage>();
        builder.Services.AddTransient<AccountPage>();
        builder.Services.AddTransient<SettingsPage>();

        // Admin Pages
        builder.Services.AddTransient<StaffLoginPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<MessagesPage>();
        builder.Services.AddTransient<MessageDetailPage>();
        builder.Services.AddTransient<QuoteRequestsPage>();
        builder.Services.AddTransient<QuoteDetailPage>();
        builder.Services.AddTransient<CatalogPage>();
        builder.Services.AddTransient<ProductEditPage>();
        builder.Services.AddTransient<GalleryManagementPage>();
        builder.Services.AddTransient<PhotoUploadPage>();
        builder.Services.AddTransient<PromotionsManagementPage>();
        builder.Services.AddTransient<PromoEditPage>();
        builder.Services.AddTransient<CustomerListPage>();
        builder.Services.AddTransient<StaffAccountsPage>();
        builder.Services.AddTransient<RoofCalculatorPage>();
        builder.Services.AddTransient<SheetCalculatorPage>();
        builder.Services.AddTransient<AppSettingsPage>();

        return builder.Build();
    }
}
