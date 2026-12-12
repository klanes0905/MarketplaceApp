namespace MarketplaceApp.Models;

public class Conversation
{
    public string Id { get; set; } = "";
    public string ProductId { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string ProductImageUrl { get; set; } = "";

    public string BuyerId { get; set; } = "";
    public string BuyerName { get; set; } = "";

    public string SellerId { get; set; } = "";
    public string SellerName { get; set; } = "";

    public string LastMessage { get; set; } = "";
    public long UpdatedAt { get; set; }
}