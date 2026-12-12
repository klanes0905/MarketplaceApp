
using System.Globalization;
using MarketplaceApp.Models;
using MarketplaceApp.Services;

namespace MarketplaceApp.Views;

public partial class EditListingPage : ContentPage
{
    private readonly Product _product;

    private readonly ProductService _service =
        new(new FirebaseDatabaseService());

    public EditListingPage(Product product)
    {
        InitializeComponent();

        _product = product;

        ProductNameEntry.Text = product.ProductName;
        DescriptionEditor.Text = product.Description;
        PriceEntry.Text = product.Price.ToString(
            CultureInfo.InvariantCulture);

        CategoryEntry.Text = product.Category;
        ImageUrlEntry.Text = product.ImageUrl;

        StatusPicker.SelectedItem =
            product.Status == "Sold" ? "Sold" : "Available";
    }

    private async void OnSaveClicked(
        object sender,
        EventArgs e)
    {
        try
        {
            var name = ProductNameEntry.Text?.Trim() ?? "";
            var description = DescriptionEditor.Text?.Trim() ?? "";
            var category = CategoryEntry.Text?.Trim() ?? "";
            var imageUrl = ImageUrlEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                await DisplayAlert(
                    "Invalid Product",
                    "Please enter a product name.",
                    "OK");
                return;
            }

            if (!decimal.TryParse(
                PriceEntry.Text,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var price) || price < 0)
            {
                await DisplayAlert(
                    "Invalid Price",
                    "Please enter a valid price.",
                    "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(category))
            {
                await DisplayAlert(
                    "Invalid Category",
                    "Please enter a product category.",
                    "OK");
                return;
            }

            if (!string.IsNullOrWhiteSpace(imageUrl) &&
                (!Uri.TryCreate(imageUrl, UriKind.Absolute, out var imageUri) ||
                 (imageUri.Scheme != Uri.UriSchemeHttp &&
                  imageUri.Scheme != Uri.UriSchemeHttps)))
            {
                await DisplayAlert(
                    "Invalid Image URL",
                    "Please enter a valid HTTP or HTTPS image URL.",
                    "OK");
                return;
            }

            SaveButton.IsEnabled = false;
            SaveButton.Text = "Saving...";

            _product.ProductName = name;
            _product.Description = description;
            _product.Price = price;
            _product.Category = category;
            _product.ImageUrl = imageUrl;
            _product.Status = StatusPicker.SelectedItem?.ToString()
                              ?? "Available";

            await _service.UpdateProductAsync(_product);

            await DisplayAlert(
                "Listing Updated",
                "Your product has been updated successfully.",
                "OK");

            await Shell.Current.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Update Failed",
                ex.Message,
                "OK");
        }
        finally
        {
            SaveButton.IsEnabled = true;
            SaveButton.Text = "Save Changes";
        }
    }
}
