
namespace MarketplaceApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(Views.ProductDetailsPage),
            typeof(Views.ProductDetailsPage));

        Routing.RegisterRoute(
            nameof(Views.ChatPage),
            typeof(Views.ChatPage));
    }
}
