
using MarketplaceApp.Services;
using MarketplaceApp.Views;

namespace MarketplaceApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Show a loading screen while checking the saved session.
        MainPage = new ContentPage
        {
            BackgroundColor = Colors.White,
            Content = new ActivityIndicator
            {
                IsRunning = true,
                Color = Color.FromArgb("#2563EB"),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            }
        };

        _ = CheckLoginSessionAsync();
    }

    private async Task CheckLoginSessionAsync()
    {
        try
        {
            var auth = new FirebaseAuthService();

            bool isLoggedIn = await auth.RestoreSessionAsync();

            if (isLoggedIn)
            {
                MainPage = new AppShell();
            }
            else
            {
                MainPage = new NavigationPage(new LoginPage())
                {
                    BarBackgroundColor = Colors.White,
                    BarTextColor = Color.FromArgb("#191A2E")
                };
            }
        }
        catch (Exception)
        {
            // Keep the saved refresh token if the failure is temporary,
            // such as an internet connection problem.
            MainPage = new NavigationPage(new LoginPage())
            {
                BarBackgroundColor = Colors.White,
                BarTextColor = Color.FromArgb("#191A2E")
            };
        }
    }
}
