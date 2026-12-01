using System.ComponentModel.DataAnnotations;
using NuviaApp.Services;

namespace NuviaApp.Views;

public sealed class LoginPage : ApiPage
{
    private readonly Entry _email = Ui.Input("tu@correo.com");
    private readonly Entry _password = Ui.Input("Tu contraseña", true);

    public LoginPage(NuviaApiClient api) : base(api, "Bienvenido a Nuvia", "Tu hogar, tus alimentos y tus compras en un solo lugar.")
    {
        NavigationPage.SetHasNavigationBar(this, false);
        _email.Keyboard = Keyboard.Email;
        _email.MaxLength = 80;
        _email.ReturnType = ReturnType.Next;
        _email.Completed += (_, _) => _password.Focus();
        _password.ReturnType = ReturnType.Go;
        _password.Completed += async (_, _) => await LoginAsync();
        var login = Ui.Button("Iniciar sesión");
        login.Clicked += async (_, _) => await LoginAsync();
        var register = Ui.Button("Crear una cuenta", true);
        register.Clicked += async (_, _) => await Navigation.PushAsync(new RegisterPage(api));
        Body.Add(Ui.Card(Ui.Stack(Ui.Heading("Inicia sesión", 20),
            Ui.Text("Correo"), _email, Ui.Text("Contraseña"), _password, login,
            Ui.Text("¿Todavía no tienes una cuenta?", 13, Ui.Muted), register)));
    }

    public void ShowNotice(string text) => Message(text);

    public void AccountCreated(string email)
    {
        _email.Text = email;
        _password.Text = "";
        Message("Cuenta creada. Ya puedes iniciar sesión.", true);
    }

    private Task LoginAsync() => RunAsync(async () =>
    {
        var email = _email.Text?.Trim() ?? "";
        if (!new EmailAddressAttribute().IsValid(email) || string.IsNullOrEmpty(_password.Text))
        {
            Message("Escribe un correo válido y tu contraseña.");
            return;
        }
        await Api.LoginAsync(email, _password.Text);
        _password.Text = "";
        ((App)Application.Current!).ShowMain();
    });
}
