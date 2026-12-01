using NuviaApp.Models;
using NuviaApp.Services;

namespace NuviaApp.Views;

public sealed class ComprasPage : ApiPage
{
    private readonly VerticalStackLayout _rows = new() { Spacing = 12 };
    private readonly Label _summary = Ui.Text("", 14, Ui.Muted);
    private List<Compra> _items = [];

    public ComprasPage(NuviaApiClient api) : base(api, "Mis compras", "Marca lo que ya compraste. Puedes volver a dejarlo pendiente.")
    {
        var refresh = Ui.Button("Actualizar lista", true);
        refresh.Clicked += async (_, _) => await LoadAsync();
        Body.Add(Ui.Row(_summary, refresh));
        Body.Add(_rows);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private Task LoadAsync() => RunAsync(async () =>
    {
        _items = await Api.ObtenerComprasAsync();
        _rows.Clear();
        Summary();
        if (_items.Count == 0)
            _rows.Add(Ui.Card(Ui.Stack(Ui.Heading("Tu lista está vacía", 19),
                Ui.Text("Añade un alimento desde la pestaña Catálogo.", 14, Ui.Muted))));
        foreach (var item in _items) AddRow(item);
    });

    private void Summary() => _summary.Text =
        $"{_items.Count(c => !c.Comprado)} pendientes · {_items.Count(c => c.Comprado)} compradas";

    private void AddRow(Compra initial)
    {
        var item = initial;
        var state = Ui.Text(item.Comprado ? "Comprado" : "Pendiente", 13, item.Comprado ? Ui.Green : Ui.Muted);
        var toggle = new Switch { IsToggled = item.Comprado, OnColor = Ui.Green, VerticalOptions = LayoutOptions.Center };
        SemanticProperties.SetDescription(toggle, $"Comprado: {item.NombreAlimento}, {item.NombreNegocio}");
        var syncing = false;
        toggle.Toggled += async (_, args) =>
        {
            if (syncing) return;
            if (Busy)
            {
                syncing = true;
                toggle.IsToggled = item.Comprado;
                syncing = false;
                return;
            }
            await RunAsync(async () =>
            {
                try
                {
                    var updated = await Api.ActualizarCompradoAsync(item.IdCompras, args.Value);
                    _items[_items.FindIndex(c => c.IdCompras == item.IdCompras)] = updated;
                    item = updated;
                    syncing = true;
                    toggle.IsToggled = item.Comprado;
                    syncing = false;
                    state.Text = item.Comprado ? "Comprado" : "Pendiente";
                    state.TextColor = item.Comprado ? Ui.Green : Ui.Muted;
                    Summary();
                }
                catch
                {
                    syncing = true;
                    toggle.IsToggled = item.Comprado;
                    syncing = false;
                    throw;
                }
            });
        };
        var description = Ui.Stack(Ui.Heading(item.NombreAlimento, 18),
            Ui.Text($"{item.Cantidad:0.###} {item.UnidadMedida} · {item.NombreNegocio}", 13, Ui.Muted),
            Ui.Text($"Precio: {item.Precio:0.00}  ·  {item.FechaAnadido.ToLocalTime():dd/MM/yyyy}", 13, Ui.Muted), state);
        _rows.Add(Ui.Card(Ui.Row(description, toggle)));
    }
}
