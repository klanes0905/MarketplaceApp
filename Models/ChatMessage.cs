namespace MarketplaceApp.Models;

public class ChatMessage
{
    public string Id { get; set; } = "";
    public string SenderId { get; set; } = "";
    public string SenderName { get; set; } = "";
    public string Text { get; set; } = "";
    public long Timestamp { get; set; }
}