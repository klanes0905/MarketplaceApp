using MarketplaceApp.Services;

namespace MarketplaceApp.Views;

public partial class LoginPage : ContentPage
{
    private readonly FirebaseAuthService _auth = new();

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            ShowError("Enter your email and password.");
            return;
        }

        try
        {
            LoginButton.IsEnabled = false;
            LoginButton.Text = "Signing in...";
            await _auth.LoginAsync(EmailEntry.Text.Trim(), PasswordEntry.Text);
            Application.Current!.MainPage = new AppShell();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            LoginButton.IsEnabled = true;
            LoginButton.Text = "Sign in";
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
