using NuviaApp.Services;
using NuviaApp.Views;

namespace NuviaApp;

public partial class AppShell : Shell
{
    public AppShell(NuviaApiClient api)
    {
        InitializeComponent();
        MainTabs.Items.Add(CreateTab("Catálogo", () => new CatalogoPage(api)));
        MainTabs.Items.Add(CreateTab("Compras", () => new ComprasPage(api)));
        MainTabs.Items.Add(CreateTab("Cuenta y hogar", () => new CuentaPage(api)));
    }

    private static Tab CreateTab(string title, Func<ContentPage> page) => new()
    {
        Title = title,
        Items = { new ShellContent { Title = title, ContentTemplate = new DataTemplate(() => page()) } }
    };
}
