
using MarketplaceApp.Models;
using MarketplaceApp.Services;

namespace MarketplaceApp.Views;

public partial class MessagesPage : ContentPage
{
    private readonly ConversationService _service =
        new(new FirebaseDatabaseService());

    private bool _isLoading;

    public MessagesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadConversationsAsync();
    }

    private async Task LoadConversationsAsync()
    {
        if (_isLoading)
            return;

        try
        {
            _isLoading = true;

            var userId = await FirebaseAuthService.GetUserIdAsync();

            if (string.IsNullOrWhiteSpace(userId))
            {
                ConversationsView.ItemsSource = null;
                return;
            }

            var conversations =
                await _service.GetMyConversationsAsync();

            var items = conversations.Select(c =>
                new ConversationListItem
                {
                    Conversation = c,

                    DisplayName = userId == c.BuyerId
                        ? c.SellerName
                        : c.BuyerName,

                    ProductName = c.ProductName,

                    LastMessage = string.IsNullOrWhiteSpace(c.LastMessage)
                        ? "Start a conversation..."
                        : c.LastMessage,

                    DateText = c.UpdatedAt > 0
                        ? DateTimeOffset
                            .FromUnixTimeMilliseconds(c.UpdatedAt)
                            .ToLocalTime()
                            .ToString("MMM d, h:mm tt")
                        : ""
                }).ToList();

            ConversationsView.ItemsSource = items;
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Messages",
                ex.Message,
                "OK");
        }
        finally
        {
            _isLoading = false;
            MessagesRefreshView.IsRefreshing = false;
        }
    }

    private async void OnRefresh(object sender, EventArgs e)
    {
        await LoadConversationsAsync();
    }

    private async void OnConversationSelected(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault()
            is not ConversationListItem selected)
        {
            return;
        }

        // Clear selection so the same conversation can be opened again.
        ConversationsView.SelectedItem = null;

        await Shell.Current.Navigation.PushAsync(
            new ChatPage(selected.Conversation));
    }

    private sealed class ConversationListItem
    {
        public Conversation Conversation { get; set; } = new();

        public string DisplayName { get; set; } = "";
        public string ProductName { get; set; } = "";
        public string LastMessage { get; set; } = "";
        public string DateText { get; set; } = "";
    }
}
