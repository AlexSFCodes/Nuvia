using System.ComponentModel.DataAnnotations;
using NuviaApp.Services;

namespace NuviaApp.Views;

public sealed class RegisterPage : ApiPage
{
    public RegisterPage(NuviaApiClient api) : base(api, "Crea tu cuenta", "Empieza a organizar las compras de tu hogar.")
    {
        var name = Ui.Input("Tu nombre");
        name.MaxLength = 50;
        var email = Ui.Input("tu@correo.com");
        email.Keyboard = Keyboard.Email;
        email.MaxLength = 80;
        var password = Ui.Input("Mínimo 6 caracteres", true);
        var confirmation = Ui.Input("Repite tu contraseña", true);
        var register = Ui.Button("Registrarme");
        register.Clicked += async (_, _) => await RunAsync(async () =>
        {
            var userName = name.Text?.Trim() ?? "";
            var mail = email.Text?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(userName) || !new EmailAddressAttribute().IsValid(mail))
            {
                Message("Escribe tu nombre y un correo válido.");
                return;
            }
            if (string.IsNullOrEmpty(password.Text) || password.Text.Length < 6)
            {
                Message("La contraseña debe tener al menos 6 caracteres.");
                return;
            }
            if (password.Text != confirmation.Text)
            {
                Message("Las contraseñas no coinciden.");
                return;
            }
            await Api.RegistrarAsync(userName, mail, password.Text);
            password.Text = confirmation.Text = "";
            var login = Navigation.NavigationStack.OfType<LoginPage>().FirstOrDefault();
            login?.AccountCreated(mail);
            await Navigation.PopAsync();
        });
        var back = Ui.Button("Ya tengo cuenta", true);
        back.Clicked += async (_, _) => await Navigation.PopAsync();
        Body.Add(Ui.Card(Ui.Stack(Ui.Text("Nombre"), name, Ui.Text("Correo"), email,
            Ui.Text("Contraseña"), password, Ui.Text("Confirmar contraseña"), confirmation, register, back)));
    }
}
