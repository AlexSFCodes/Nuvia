using NuviaApp.Services;

namespace NuviaApp.Views;

public abstract class ApiPage : ContentPage
{
    protected readonly NuviaApiClient Api;
    protected readonly VerticalStackLayout Body = new() { Spacing = 20 };
    private readonly Label _message = Ui.Text("", 14);
    private readonly ActivityIndicator _spinner = new() { Color = Ui.Green, IsVisible = false };
    protected bool Busy { get; private set; }

    protected ApiPage(NuviaApiClient api, string title, string subtitle)
    {
        Api = api;
        Title = title;
        BackgroundColor = Ui.Background;
        var content = Ui.Stack(Ui.Text("NUVIA", 13, Ui.Green), Ui.Heading(title),
            Ui.Text(subtitle, 14, Ui.Muted), _message, _spinner, Body);
        content.Spacing = 16;
        content.Padding = new Thickness(24, 28);
        content.MaximumWidthRequest = 860;
        content.HorizontalOptions = LayoutOptions.Fill;
        _message.IsVisible = false;
        Content = new ScrollView { Content = content };
    }

    protected void Message(string text, bool success = false)
    {
        _message.Text = text;
        _message.TextColor = success ? Ui.Green : Color.FromArgb("#A12F2F");
        _message.IsVisible = !string.IsNullOrEmpty(text);
        SemanticScreenReader.Announce(text);
        if (!success && Content is ScrollView scroll && scroll.Handler is not null)
            _ = scroll.ScrollToAsync(0, 0, true);
    }

    protected async Task RunAsync(Func<Task> action)
    {
        if (Busy) return;
        Busy = true;
        Body.IsEnabled = false;
        _spinner.IsVisible = _spinner.IsRunning = true;
        _message.IsVisible = false;
        try { await action(); }
        catch (ApiException exception)
        {
            if (exception.SessionExpired) ((App)Application.Current!).ShowLogin(exception.Message);
            else Message(exception.Message);
        }
        catch (HttpRequestException) { Message("No se pudo conectar con Nuvia. Comprueba que la API esté encendida."); }
        catch (TaskCanceledException) { Message("La conexión tardó demasiado. Vuelve a intentarlo."); }
        catch (Exception exception)
        {
            System.Diagnostics.Debug.WriteLine(exception);
            Message("Ocurrió un problema. Vuelve a intentarlo.");
        }
        finally
        {
            Busy = false;
            Body.IsEnabled = true;
            _spinner.IsRunning = _spinner.IsVisible = false;
        }
    }
}
