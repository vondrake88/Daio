namespace Daio
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            var dark = Preferences.Default.Get("dark_theme", false);
            UserAppTheme = dark ? AppTheme.Dark : AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var splash = IPlatformApplication.Current!.Services.GetRequiredService<Views.SplashPage>();
            return new Window(splash);
        }
    }
}