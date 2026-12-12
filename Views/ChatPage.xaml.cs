
using MarketplaceApp.Models;
using MarketplaceApp.Services;

namespace MarketplaceApp.Views;

public partial class ChatPage : ContentPage
{
    private readonly Conversation _conversation;

    private readonly ConversationService _service =
        new(new FirebaseDatabaseService());

    public ChatPage(Conversation conversation)
    {
        InitializeComponent();

        _conversation = conversation;

        ChatProductName.Text = conversation.ProductName;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            // Get the currently logged-in user.
            var currentUserId =
                await FirebaseAuthService.GetUserIdAsync();

            // Display the other person's name.
            ChatSellerName.Text =
                currentUserId == _conversation.BuyerId
                    ? _conversation.SellerName
                    : _conversation.BuyerName;

            await LoadMessagesAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Chat Error", ex.Message, "OK");
        }
    }

    private async Task LoadMessagesAsync()
    {
        try
        {
            var messages =
                await _service.GetMessagesAsync(_conversation.Id);

            MessagesView.ItemsSource = messages;

            if (messages.Count > 0)
            {
                MessagesView.ScrollTo(
                    messages[^1],
                    position: ScrollToPosition.End,
                    animate: false);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Chat", ex.Message, "OK");
        }
    }

    private async void OnRefresh(object sender, EventArgs e)
    {
        await LoadMessagesAsync();
        MessagesRefreshView.IsRefreshing = false;
    }

    private async void OnSendCompleted(object sender, EventArgs e)
    {
        await SendMessageAsync();
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        await SendMessageAsync();
    }

    private async Task SendMessageAsync()
    {
        var message = MessageEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(message))
            return;

        try
        {
            SendButton.IsEnabled = false;

            await _service.SendMessageAsync(
                _conversation.Id,
                message);

            MessageEntry.Text = "";

            await LoadMessagesAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Message Error",
                ex.Message,
                "OK");
        }
        finally
        {
            SendButton.IsEnabled = true;
        }
    }
}
