
using MarketplaceApp.Models;
using MarketplaceApp.Services;

namespace MarketplaceApp.Views;

public partial class HomePage : ContentPage
{
    private readonly ProductService _products =
        new(new FirebaseDatabaseService());

    private List<Product> _allProducts = [];

    public HomePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        try
        {
            _allProducts = await _products.GetProductsAsync();
            ProductsView.ItemsSource = _allProducts;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Marketplace", ex.Message, "OK");
        }
    }

    private void OnSearchChanged(object sender, TextChangedEventArgs e)
    {
        var query = e.NewTextValue?.Trim() ?? "";

        ProductsView.ItemsSource = _allProducts
            .Where(p =>
                p.ProductName.Contains(
                    query, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(
                    query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private void OnCategoryClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.Text != "All")
        {
            ProductsView.ItemsSource = _allProducts
                .Where(p => p.Category.Equals(
                    button.Text,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        else
        {
            ProductsView.ItemsSource = _allProducts;
        }
    }

    private async void OnProductTapped(
    object sender, TappedEventArgs e)
    {
        try
        {
            if (sender is not BindableObject view)
                throw new Exception("Tapped object is not a BindableObject.");

            if (view.BindingContext is not Product product)
                throw new Exception("Product binding context is missing.");

            if (Shell.Current is null)
                throw new Exception("Shell.Current is null.");

            await Shell.Current.Navigation.PushAsync(
                new ProductDetailsPage(product));
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Navigation Error",
                ex.ToString(),
                "OK");
        }
    }
}
