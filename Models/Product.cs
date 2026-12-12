namespace MarketplaceApp.Models;

public class Product
{
    public string Id { get; set; } = "";

    public string ProductName { get; set; } = "";

    public string Description { get; set; } = "";

    public decimal Price { get; set; }

    public string Category { get; set; } = "Other";

    // Keep this for compatibility with older listings.
    // It will contain the first product image.
    public string ImageUrl { get; set; } = "";

    // New: supports up to 10 product image URLs.
    public List<string> ImageUrls { get; set; } = [];

    // Cloudinary public IDs for permanent image deletion.
    public List<string> ImagePublicIds { get; set; } = [];

    public string SellerId { get; set; } = "";

    public string SellerName { get; set; } = "";

    public string Status { get; set; } = "Available";

    public long DatePosted { get; set; }

    public string FormattedPrice => $"₱{Price:N2}";
}