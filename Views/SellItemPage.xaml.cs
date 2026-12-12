using System.Collections.ObjectModel;
using System.Globalization;
using MarketplaceApp.Models;
using MarketplaceApp.Services;

namespace MarketplaceApp.Views;

public partial class SellItemPage : ContentPage
{
    private readonly ProductService _products =
        new(new FirebaseDatabaseService());

    private readonly CloudinaryImageService _cloudinary = new();

    private readonly ObservableCollection<SelectedProductImage> _selectedImages = [];

    public SellItemPage()
    {
        InitializeComponent();

        ImageCollection.ItemsSource = _selectedImages;
    }

    private async void OnSelectImagesClicked(object sender, EventArgs e)
    {
        try
        {
            if (_selectedImages.Count >= 10)
            {
                ShowError("You can only select up to 10 images.");
                return;
            }

            var remaining = 10 - _selectedImages.Count;

            var files = await FilePicker.Default.PickMultipleAsync(
                new PickOptions
                {
                    PickerTitle = "Select product images",
                    FileTypes = FilePickerFileType.Images
                });

            if (files is null)
                return;

            var selectedFiles = files.ToList();

            if (selectedFiles.Count > remaining)
            {
                ShowError($"You can only add {remaining} more image(s).");
                return;
            }

            foreach (var file in selectedFiles)
            {
                var image = new SelectedProductImage
                {
                    File = file,
                    Preview = ImageSource.FromStream(
                        () => file.OpenReadAsync().GetAwaiter().GetResult())
                };

                _selectedImages.Add(image);
            }

            UpdateImageCount();
            StatusLabel.IsVisible = false;
        }
        catch (Exception ex)
        {
            ShowError($"Unable to select images: {ex.Message}");
        }
    }

    private void OnRemoveImageClicked(object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.BindingContext is SelectedProductImage image)
        {
            _selectedImages.Remove(image);
            UpdateImageCount();
        }
    }

    private void UpdateImageCount()
    {
        ImageCountLabel.Text =
            $"{_selectedImages.Count} of 10 images selected";
    }

    private async void OnPublishClicked(object sender, EventArgs e)
    {
        StatusLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
            string.IsNullOrWhiteSpace(PriceEntry.Text) ||
            CategoryPicker.SelectedItem is null)
        {
            ShowError("Enter a product name, price, and category.");
            return;
        }

        if (!decimal.TryParse(
                PriceEntry.Text,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var price) || price < 0)
        {
            ShowError("Enter a valid price.");
            return;
        }

        try
        {
            PublishButton.IsEnabled = false;
            SelectImagesButton.IsEnabled = false;
            PublishButton.Text = "Uploading images...";

            var imageUrls = new List<string>();

            // Upload selected images to Cloudinary.
            foreach (var image in _selectedImages)
            {
                var url = await _cloudinary.UploadImageAsync(image.File);
                imageUrls.Add(url);
            }

            PublishButton.Text = "Publishing listing...";

            var product = new Product
            {
                ProductName = NameEntry.Text.Trim(),
                Description = DescriptionEditor.Text?.Trim() ?? "",
                Price = price,
                Category = CategoryPicker.SelectedItem.ToString()!,

                // Save all image URLs.
                ImageUrls = imageUrls,

                // Keep the first image in ImageUrl for older UI components.
                ImageUrl = imageUrls.FirstOrDefault() ?? ""
            };

            await _products.AddProductAsync(product);

            await DisplayAlert(
                "Success",
                "Your product listing was published.",
                "OK");

            ClearForm();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            PublishButton.IsEnabled = true;
            SelectImagesButton.IsEnabled = true;
            PublishButton.Text = "Publish listing";
        }
    }

    private void ClearForm()
    {
        NameEntry.Text = "";
        DescriptionEditor.Text = "";
        PriceEntry.Text = "";
        CategoryPicker.SelectedItem = null;

        _selectedImages.Clear();
        UpdateImageCount();

        StatusLabel.IsVisible = false;
    }

    private void ShowError(string message)
    {
        StatusLabel.Text = message;
        StatusLabel.IsVisible = true;
    }

    private sealed class SelectedProductImage
    {
        public FileResult File { get; set; } = null!;
        public ImageSource Preview { get; set; } = null!;
    }
}