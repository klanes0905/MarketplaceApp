using MarketplaceApp.Services;

namespace MarketplaceApp.Views;

public partial class RegisterPage : ContentPage
{
    private readonly FirebaseAuthService _auth = new();

    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
            string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            ShowError("Complete all fields.");
            return;
        }

        if (PasswordEntry.Text.Length < 6)
        {
            ShowError("Password must contain at least 6 characters.");
            return;
        }

        try
        {
            CreateButton.IsEnabled = false;
            CreateButton.Text = "Creating account...";
            await _auth.RegisterAsync(NameEntry.Text.Trim(), EmailEntry.Text.Trim(),
                PasswordEntry.Text);
            Application.Current!.MainPage = new AppShell();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            CreateButton.IsEnabled = true;
            CreateButton.Text = "Create account";
        }
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
