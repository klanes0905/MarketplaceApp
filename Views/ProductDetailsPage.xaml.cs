
using MarketplaceApp.Models;
using MarketplaceApp.Services;

namespace MarketplaceApp.Views;

public partial class ProductDetailsPage : ContentPage
{
    private readonly Product _product;

    private readonly FirebaseDatabaseService _database = new();

    private readonly ConversationService _conversations =
        new(new FirebaseDatabaseService());

    private bool _isOwnListing;

    public ProductDetailsPage(Product product)
    {
        InitializeComponent();

        _product = product;

        ProductNameLabel.Text = product.ProductName;
        PriceLabel.Text = product.FormattedPrice;
        CategoryLabel.Text = product.Category;

        DescriptionLabel.Text =
            string.IsNullOrWhiteSpace(product.Description)
                ? "No description provided."
                : product.Description;

        ProductImage.Source =
            string.IsNullOrWhiteSpace(product.ImageUrl)
                ? null
                : ImageSource.FromUri(new Uri(product.ImageUrl));

        SellerNameLabel.Text =
            string.IsNullOrWhiteSpace(product.SellerName)
                ? "Seller"
                : product.SellerName;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadSellerAsync();
    }

    private async Task LoadSellerAsync()
    {
        try
        {
            var token = await FirebaseAuthService.GetIdTokenAsync();
            var currentUserId = await FirebaseAuthService.GetUserIdAsync();

            if (string.IsNullOrWhiteSpace(token))
                return;

            // Check whether the current user owns this product.
            _isOwnListing =
                !string.IsNullOrWhiteSpace(currentUserId) &&
                currentUserId == _product.SellerId;

            MessageSellerButton.IsVisible = !_isOwnListing;
            OwnListingLabel.IsVisible = _isOwnListing;

            var seller = await _database.GetAsync<UserProfile>(
                $"users/{_product.SellerId}", token);

            if (seller is not null)
            {
                SellerNameLabel.Text =
                    string.IsNullOrWhiteSpace(seller.Username)
                        ? "Seller"
                        : seller.Username;

                SellerEmailLabel.Text = seller.Email;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    private async void OnMessageSellerClicked(
        object sender,
        EventArgs e)
    {
        try
        {
            if (_isOwnListing)
            {
                await DisplayAlert(
                    "Your Listing",
                    "You cannot message yourself about your own listing.",
                    "OK");

                return;
            }

            MessageSellerButton.IsEnabled = false;
            MessageSellerButton.Text = "Opening conversation...";

            var conversation =
                await _conversations.GetOrCreateAsync(_product);

            await Shell.Current.Navigation.PushAsync(
                new ChatPage(conversation));
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Unable to open chat",
                ex.Message,
                "OK");
        }
        finally
        {
            MessageSellerButton.IsEnabled = true;
            MessageSellerButton.Text = "Message Seller";
        }
    }
}
