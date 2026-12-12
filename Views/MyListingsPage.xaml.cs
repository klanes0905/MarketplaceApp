
using MarketplaceApp.Models;
using MarketplaceApp.Services;

namespace MarketplaceApp.Views;

public partial class MyListingsPage : ContentPage
{
    private readonly ProductService _products =
        new(new FirebaseDatabaseService());

    private bool _isLoading;

    public MyListingsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadListingsAsync();
    }

    // LOAD SELLER'S LISTINGS
    private async Task LoadListingsAsync()
    {
        if (_isLoading)
            return;

        try
        {
            _isLoading = true;

            var listings = await _products.GetMyListingsAsync();

            var items = listings.Select(p => new ListingDisplayItem
            {
                Id = p.Id,
                ProductName = p.ProductName,
                Description = p.Description,
                Price = p.Price,
                Category = p.Category,
                ImageUrl = p.ImageUrl,
                ImageUrls = p.ImageUrls,
                ImagePublicIds = p.ImagePublicIds,
                SellerId = p.SellerId,
                SellerName = p.SellerName,
                Status = p.Status,
                DatePosted = p.DatePosted
            }).ToList();

            ListingsView.ItemsSource = items;
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "My Listings",
                ex.Message,
                "OK");
        }
        finally
        {
            _isLoading = false;
            ListingsRefreshView.IsRefreshing = false;
        }
    }

    // PULL TO REFRESH
    private async void OnRefresh(object sender, EventArgs e)
    {
        await LoadListingsAsync();
    }

    // OPEN EDIT LISTING PAGE
    private async void OnListingSelected(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault()
            is not ListingDisplayItem selected)
            return;

        ListingsView.SelectedItem = null;

        var product = new Product
        {
            Id = selected.Id,
            ProductName = selected.ProductName,
            Description = selected.Description,
            Price = selected.Price,
            Category = selected.Category,
            ImageUrl = selected.ImageUrl,
            ImageUrls = selected.ImageUrls,
            ImagePublicIds = selected.ImagePublicIds,
            SellerId = selected.SellerId,
            SellerName = selected.SellerName,
            Status = selected.Status,
            DatePosted = selected.DatePosted
        };

        await Shell.Current.Navigation.PushAsync(
            new EditListingPage(product));
    }

    // DELETE LISTING
    private async void OnDeleteListingClicked(
        object sender,
        EventArgs e)
    {
        if (sender is not Button button ||
            button.BindingContext is not ListingDisplayItem listing)
            return;

        bool confirm = await DisplayAlert(
            "Delete Listing",
            $"Are you sure you want to permanently delete '{listing.ProductName}'?",
            "Delete",
            "Cancel");

        if (!confirm)
            return;

        try
        {
            button.IsEnabled = false;
            button.Text = "Deleting...";

            await _products.DeleteProductAsync(listing.Id);

            await DisplayAlert(
                "Deleted",
                "Your listing has been successfully deleted.",
                "OK");

            await LoadListingsAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Delete Failed",
                ex.Message,
                "OK");
        }
        finally
        {
            button.IsEnabled = true;
            button.Text = "Delete listing";
        }
    }

    // LISTING DISPLAY MODEL
    private sealed class ListingDisplayItem : Product
    {
        public string StatusColor =>
            Status == "Available" ? "#16A34A" : "#D64545";
    }
}
