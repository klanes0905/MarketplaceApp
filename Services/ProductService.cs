
using MarketplaceApp.Models;

namespace MarketplaceApp.Services;

public sealed class ProductService
{
    private readonly FirebaseDatabaseService _database;

    public ProductService(FirebaseDatabaseService database)
    {
        _database = database;
    }

    // GET ALL AVAILABLE PRODUCTS
    public async Task<List<Product>> GetProductsAsync()
    {
        var token = await FirebaseAuthService.GetIdTokenAsync();

        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("Please log in again.");

        var records =
            await _database.GetAsync<Dictionary<string, Product>>(
                "products", token);

        if (records is null)
            return [];

        return records.Select(item =>
        {
            item.Value.Id = item.Key;
            return item.Value;
        })
        .Where(p => p.Status == "Available")
        .OrderByDescending(p => p.DatePosted)
        .ToList();
    }

    // ADD NEW PRODUCT
    public async Task AddProductAsync(Product product)
    {
        var token = await FirebaseAuthService.GetIdTokenAsync();
        var userId = await FirebaseAuthService.GetUserIdAsync();

        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException("Please log in again.");
        }

        product.SellerId = userId;
        product.DatePosted =
            DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        product.Status = "Available";

        await _database.PostAsync("products", product, token);
    }

    // GET CURRENT SELLER'S LISTINGS
    public async Task<List<Product>> GetMyListingsAsync()
    {
        var token = await FirebaseAuthService.GetIdTokenAsync();
        var userId = await FirebaseAuthService.GetUserIdAsync();

        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException("Please log in again.");
        }

        var records =
            await _database.GetAsync<Dictionary<string, Product>>(
                "products", token);

        if (records is null)
            return [];

        return records
            .Where(item => item.Value.SellerId == userId)
            .Select(item =>
            {
                item.Value.Id = item.Key;
                return item.Value;
            })
            .OrderByDescending(p => p.DatePosted)
            .ToList();
    }

    // UPDATE EXISTING PRODUCT
    public async Task UpdateProductAsync(Product product)
    {
        var token = await FirebaseAuthService.GetIdTokenAsync();
        var userId = await FirebaseAuthService.GetUserIdAsync();

        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException("Please log in again.");
        }

        if (string.IsNullOrWhiteSpace(product.Id))
            throw new InvalidOperationException("Product ID is missing.");

        var existing = await _database.GetAsync<Product>(
            $"products/{product.Id}", token);

        if (existing is null)
            throw new InvalidOperationException("Listing not found.");

        if (existing.SellerId != userId)
        {
            throw new UnauthorizedAccessException(
                "You can only edit your own listings.");
        }

        product.SellerId = existing.SellerId;
        product.SellerName = existing.SellerName;
        product.DatePosted = existing.DatePosted;

        await _database.PutAsync(
            $"products/{product.Id}",
            product,
            token);
    }
    // DELETE A LISTING
    public async Task DeleteProductAsync(string productId)
    {
        var token = await FirebaseAuthService.GetIdTokenAsync();
        var userId = await FirebaseAuthService.GetUserIdAsync();

        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException("Please log in again.");
        }

        if (string.IsNullOrWhiteSpace(productId))
            throw new InvalidOperationException("Product ID is missing.");

        var existing = await _database.GetAsync<Product>(
            $"products/{productId}", token);

        if (existing is null)
            throw new InvalidOperationException("Listing not found.");

        if (existing.SellerId != userId)
        {
            throw new UnauthorizedAccessException(
                "You can only delete your own listings.");
        }

        await _database.DeleteAsync(
            $"products/{productId}", token);
    }
}
