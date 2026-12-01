using NuviaApp.Services;
using NuviaApp.Views;

namespace NuviaApp;

public partial class App : Application
{
    private readonly NuviaApiClient _api;

    public App(NuviaApiClient api)
    {
        InitializeComponent();
        _api = api;
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(LoginRoot()) { Title = "Nuvia", Width = 1000, Height = 760, MinimumWidth = 600, MinimumHeight = 580 };

    private NavigationPage LoginRoot(string? message = null)
    {
        var page = new LoginPage(_api);
        if (message is not null) page.ShowNotice(message);
        return new NavigationPage(page) { BarBackgroundColor = Ui.Background, BarTextColor = Ui.Green };
    }

    public void ShowLogin(string? message = null)
    {
        _api.CerrarSesion();
        Windows[0].Page = LoginRoot(message);
    }

    public void ShowMain() => Windows[0].Page = new AppShell(_api);
}
