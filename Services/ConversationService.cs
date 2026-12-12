
using MarketplaceApp.Models;

namespace MarketplaceApp.Services;

public class ConversationService
{
    private readonly FirebaseDatabaseService _database;

    public ConversationService(FirebaseDatabaseService database)
    {
        _database = database;
    }

    // Get the currently authenticated user.
    private async Task<(string token, string userId)> GetCurrentUserAsync()
    {
        var token = await FirebaseAuthService.GetIdTokenAsync();
        var userId = await FirebaseAuthService.GetUserIdAsync();

        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException(
                "Your session has expired. Please log in again.");
        }

        return (token, userId);
    }

    // Create a conversation or retrieve an existing one.
    public async Task<Conversation> GetOrCreateAsync(Product product)
    {
        var (token, buyerId) = await GetCurrentUserAsync();

        if (string.IsNullOrWhiteSpace(product.Id))
            throw new InvalidOperationException("Product ID is missing.");

        if (string.IsNullOrWhiteSpace(product.SellerId))
            throw new InvalidOperationException("Seller information is missing.");

        if (buyerId == product.SellerId)
            throw new InvalidOperationException(
                "You cannot message yourself.");

        // Retrieve only the current buyer's profile.
        var buyer = await _database.GetAsync<UserProfile>(
            $"users/{buyerId}", token);

        var conversationId =
            $"{product.Id}_{buyerId}_{product.SellerId}";

        // Check the buyer's conversation index first.
        var conversation = await _database.GetAsync<Conversation>(
            $"userConversations/{buyerId}/{conversationId}", token);

        // If the index exists, retrieve the actual conversation.
        if (conversation is not null)
        {
            conversation = await _database.GetAsync<Conversation>(
                $"conversations/{conversationId}", token);

            if (conversation is null)
                throw new InvalidOperationException(
                    "The conversation index exists, but its conversation record is missing.");
        }
        else
        {
            // Create a new conversation.
            conversation = new Conversation
            {
                Id = conversationId,

                ProductId = product.Id,
                ProductName = product.ProductName,
                ProductImageUrl = product.ImageUrl,

                BuyerId = buyerId,
                BuyerName = buyer?.Username ?? "Buyer",

                SellerId = product.SellerId,
                SellerName = string.IsNullOrWhiteSpace(product.SellerName)
                    ? "Seller"
                    : product.SellerName,

                LastMessage = "",
                UpdatedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            await _database.PutAsync(
                $"conversations/{conversationId}",
                conversation,
                token);
        }

        // Save conversation references for both users.
        await _database.PutAsync(
            $"userConversations/{buyerId}/{conversationId}",
            conversation,
            token);

        await _database.PutAsync(
            $"userConversations/{product.SellerId}/{conversationId}",
            conversation,
            token);

        return conversation;
    }

    // Retrieve all conversations belonging to the current user.
    public async Task<List<Conversation>> GetMyConversationsAsync()
    {
        var (token, userId) = await GetCurrentUserAsync();

        var records =
            await _database.GetAsync<Dictionary<string, Conversation>>(
                $"userConversations/{userId}", token);

        if (records is null)
            return [];

        return records.Select(item =>
        {
            item.Value.Id = item.Key;
            return item.Value;
        })
        .OrderByDescending(c => c.UpdatedAt)
        .ToList();
    }

    // Retrieve messages from a conversation.
    public async Task<List<ChatMessage>> GetMessagesAsync(
        string conversationId)
    {
        var (token, userId) = await GetCurrentUserAsync();

        var conversation = await _database.GetAsync<Conversation>(
            $"conversations/{conversationId}", token);

        if (conversation is null)
            throw new InvalidOperationException("Conversation not found.");

        if (userId != conversation.BuyerId &&
            userId != conversation.SellerId)
        {
            throw new UnauthorizedAccessException(
                "You are not part of this conversation.");
        }

        var records =
            await _database.GetAsync<Dictionary<string, ChatMessage>>(
                $"conversations/{conversationId}/messages", token);

        if (records is null)
            return [];

        return records.Select(item =>
        {
            item.Value.Id = item.Key;
            return item.Value;
        })
        .OrderBy(m => m.Timestamp)
        .ToList();
    }

    // Send a message.
    public async Task SendMessageAsync(
        string conversationId,
        string messageText)
    {
        var (token, userId) = await GetCurrentUserAsync();

        if (string.IsNullOrWhiteSpace(messageText))
            return;

        // Retrieve and validate the conversation.
        var conversation = await _database.GetAsync<Conversation>(
            $"conversations/{conversationId}", token);

        if (conversation is null)
            throw new InvalidOperationException("Conversation not found.");

        if (userId != conversation.BuyerId &&
            userId != conversation.SellerId)
        {
            throw new UnauthorizedAccessException(
                "You are not part of this conversation.");
        }

        // Retrieve the sender's profile.
        var profile = await _database.GetAsync<UserProfile>(
            $"users/{userId}", token);

        var message = new ChatMessage
        {
            SenderId = userId,
            SenderName = profile?.Username ?? "User",
            Text = messageText.Trim(),
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        // Add the message without replacing existing messages.
        await _database.PostAsync(
            $"conversations/{conversationId}/messages",
            message,
            token);

        // Update conversation metadata only.
        await _database.PutAsync(
            $"conversations/{conversationId}/LastMessage",
            message.Text,
            token);

        await _database.PutAsync(
            $"conversations/{conversationId}/UpdatedAt",
            message.Timestamp,
            token);

        // Update the buyer's conversation preview.
        await _database.PutAsync(
            $"userConversations/{conversation.BuyerId}/{conversationId}/LastMessage",
            message.Text,
            token);

        await _database.PutAsync(
            $"userConversations/{conversation.BuyerId}/{conversationId}/UpdatedAt",
            message.Timestamp,
            token);

        // Update the seller's conversation preview.
        await _database.PutAsync(
            $"userConversations/{conversation.SellerId}/{conversationId}/LastMessage",
            message.Text,
            token);

        await _database.PutAsync(
            $"userConversations/{conversation.SellerId}/{conversationId}/UpdatedAt",
            message.Timestamp,
            token);
    }
}
