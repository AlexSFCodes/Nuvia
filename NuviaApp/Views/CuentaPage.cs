using System.Globalization;
using NuviaApp.Models;
using NuviaApp.Services;

namespace NuviaApp.Views;

public sealed class CuentaPage : ApiPage
{
    private readonly Label _name = Ui.Heading("", 20);
    private readonly Label _email = Ui.Text("", 14, Ui.Muted);
    private readonly Entry _budget = Ui.Input("0.00");
    private readonly Entry _size = Ui.Input("1");
    private readonly Editor _restrictions = new()
    {
        Placeholder = "Por ejemplo:\nsin lactosa\nmaní", AutoSize = EditorAutoSizeOption.TextChanges,
        MinimumHeightRequest = 100, TextColor = Ui.Ink, BackgroundColor = Colors.White
    };

    public CuentaPage(NuviaApiClient api) : base(api, "Cuenta y hogar", "Consulta tu cuenta y ajusta las preferencias de tu hogar.")
    {
        _budget.Keyboard = Keyboard.Numeric;
        _size.Keyboard = Keyboard.Numeric;
        var save = Ui.Button("Guardar hogar");
        save.Clicked += async (_, _) => await SaveAsync();
        var logout = new ToolbarItem { Text = "Cerrar sesión" };
        logout.Clicked += (_, _) => ((App)Application.Current!).ShowLogin();
        ToolbarItems.Add(logout);
        Body.Add(Ui.Card(Ui.Stack(Ui.Text("MI CUENTA", 12, Ui.Green), _name, _email)));
        Body.Add(Ui.Card(Ui.Stack(Ui.Heading("Mi hogar", 20),
            Ui.Text("Presupuesto semanal"), _budget,
            Ui.Text("Tamaño del hogar"), _size,
            Ui.Text("Restricciones alimentarias"), _restrictions,
            Ui.Text("Escribe una restricción por línea. Déjalo vacío si no tienes.", 12, Ui.Muted), save)));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RunAsync(async () => Show(await Api.ObtenerCuentaAsync()));
    }

    private void Show(CuentaHogar account)
    {
        _name.Text = account.NombreUsuario;
        _email.Text = account.Email;
        _budget.Text = account.Presupuesto.ToString("0.00", CultureInfo.CurrentCulture);
        _size.Text = account.TamanoHogar.ToString(CultureInfo.InvariantCulture);
        _restrictions.Text = string.Join("\n", account.Restricciones);
    }

    private Task SaveAsync() => RunAsync(async () =>
    {
        var value = (_budget.Text ?? "").Trim().Replace(',', '.');
        if (!decimal.TryParse(value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var budget) || budget < 0 || budget > 9999999999999999.99m
                || decimal.Round(budget, 2) != budget)
        {
            Message("Escribe un presupuesto válido, mayor o igual a cero y con hasta dos decimales.");
            return;
        }
        if (!int.TryParse(_size.Text?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var size) || size < 1)
        {
            Message("El tamaño del hogar debe ser un número entero mayor o igual a uno.");
            return;
        }
        var restrictions = (_restrictions.Text ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        Show(await Api.GuardarHogarAsync(budget, size, restrictions));
        Message("Los datos de tu hogar se guardaron.", true);
    });
}
