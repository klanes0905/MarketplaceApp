
using MarketplaceApp.Models;
using MarketplaceApp.Services;

namespace MarketplaceApp.Views;

public partial class ProfilePage : ContentPage
{
    private readonly FirebaseDatabaseService _database = new();

    private UserProfile? _currentProfile;

    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadProfileAsync();
    }

    private async Task LoadProfileAsync()
    {
        try
        {
            var token = await FirebaseAuthService.GetIdTokenAsync();
            var userId = await FirebaseAuthService.GetUserIdAsync();

            if (string.IsNullOrWhiteSpace(token) ||
                string.IsNullOrWhiteSpace(userId))
            {
                await DisplayAlert(
                    "Account",
                    "Please log in again.",
                    "OK");

                return;
            }

            _currentProfile = await _database.GetAsync<UserProfile>(
                $"users/{userId}", token);

            if (_currentProfile is null)
            {
                await DisplayAlert(
                    "Account",
                    "Unable to load your account information.",
                    "OK");

                return;
            }

            NicknameLabel.Text =
                string.IsNullOrWhiteSpace(_currentProfile.Username)
                    ? "Marketplace User"
                    : _currentProfile.Username;

            EmailLabel.Text = _currentProfile.Email;
            UserIdLabel.Text = _currentProfile.UserId;

            DateJoinedLabel.Text =
                _currentProfile.DateCreated > 0
                    ? DateTimeOffset
                        .FromUnixTimeMilliseconds(_currentProfile.DateCreated)
                        .ToLocalTime()
                        .ToString("MMMM d, yyyy")
                    : "Not available";
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Account Error",
                ex.Message,
                "OK");
        }
    }

    private async void OnEditNicknameClicked(
        object sender,
        EventArgs e)
    {
        try
        {
            if (_currentProfile is null)
            {
                await DisplayAlert(
                    "Account",
                    "Your account information is not loaded yet.",
                    "OK");

                return;
            }

            var newNickname = await DisplayPromptAsync(
                "Edit Nickname",
                "Enter your new marketplace nickname:",
                "Save",
                "Cancel",
                "Nickname",
                maxLength: 30,
                initialValue: _currentProfile.Username);

            if (newNickname is null)
                return;

            newNickname = newNickname.Trim();

            if (string.IsNullOrWhiteSpace(newNickname))
            {
                await DisplayAlert(
                    "Invalid Nickname",
                    "Nickname cannot be empty.",
                    "OK");

                return;
            }

            var token = await FirebaseAuthService.GetIdTokenAsync();

            if (string.IsNullOrWhiteSpace(token))
                throw new InvalidOperationException("Please log in again.");

            // Update only the Username field in Firebase.
            await _database.PutAsync(
    $"users/{_currentProfile.UserId}/username",
    newNickname,
    token);

            _currentProfile.Username = newNickname;
            NicknameLabel.Text = newNickname;

            await DisplayAlert(
                "Profile Updated",
                "Your nickname has been updated successfully.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Update Failed",
                ex.Message,
                "OK");
        }
    }

    private async void OnLogoutClicked(
        object sender,
        EventArgs e)
    {
        var confirm = await DisplayAlert(
            "Sign out",
            "Are you sure you want to sign out?",
            "Sign out",
            "Cancel");

        if (!confirm)
            return;

        FirebaseAuthService.Logout();

        Application.Current!.MainPage =
            new NavigationPage(new LoginPage());
    }
}
