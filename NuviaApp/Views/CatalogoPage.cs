using NuviaApp.Models;
using NuviaApp.Services;

namespace NuviaApp.Views;

public sealed class CatalogoPage : ApiPage
{
    private readonly Entry _search = Ui.Input("Buscar alimento por nombre");
    private readonly VerticalStackLayout _foods = new() { Spacing = 10 };
    private readonly VerticalStackLayout _offers = new() { Spacing = 12 };
    private readonly Label _results = Ui.Text("", 13, Ui.Muted);
    private readonly Label _detailTitle = Ui.Heading("", 20);
    private readonly Label _detailDescription = Ui.Text("", 14, Ui.Muted);
    private readonly Border _detail;

    public CatalogoPage(NuviaApiClient api) : base(api, "Catálogo de alimentos", "Busca un alimento, compara negocios y añádelo a tu lista.")
    {
        _search.MaxLength = 100;
        _search.ReturnType = ReturnType.Search;
        _search.Completed += async (_, _) => await LoadAsync();
        var searchButton = Ui.Button("Buscar");
        searchButton.Clicked += async (_, _) => await LoadAsync();
        Body.Add(Ui.Row(_search, searchButton));
        Body.Add(_results);
        Body.Add(_foods);
        _detail = Ui.Card(Ui.Stack(_detailTitle, _detailDescription, Ui.Text("NEGOCIOS QUE LO OFRECEN", 12, Ui.Green), _offers));
        _detail.IsVisible = false;
        Body.Add(_detail);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private Task LoadAsync() => RunAsync(async () =>
    {
        var foods = await Api.ObtenerAlimentosAsync(_search.Text);
        _foods.Clear();
        _detail.IsVisible = false;
        _results.Text = string.IsNullOrWhiteSpace(_search.Text)
            ? $"Primeros cinco alimentos · {foods.Count} disponibles"
            : $"{foods.Count} resultados para «{_search.Text.Trim()}»";
        if (foods.Count == 0)
            _foods.Add(Ui.Text("No hay alimentos que mostrar. Prueba con otro nombre.", 15, Ui.Muted));
        foreach (var food in foods)
        {
            var button = Ui.Button($"{food.Nombre}\n{food.Presentacion}", true);
            button.MinimumHeightRequest = 68;
            SemanticProperties.SetHint(button, "Consultar negocios y precios");
            button.Clicked += async (_, _) => await SelectAsync(food.IdAlimento);
            _foods.Add(button);
        }
    });

    private Task SelectAsync(int id) => RunAsync(async () =>
    {
        _detail.IsVisible = false;
        var foodTask = Api.ObtenerAlimentoAsync(id);
        var offersTask = Api.ObtenerOfertasAsync(id);
        await Task.WhenAll(foodTask, offersTask);
        var food = await foodTask;
        _detailTitle.Text = food.Nombre;
        _detailDescription.Text = food.Presentacion;
        _offers.Clear();
        var offers = await offersTask;
        if (offers.Count == 0)
            _offers.Add(Ui.Text("Todavía no hay negocios que ofrezcan este alimento.", 14, Ui.Muted));
        foreach (var offer in offers)
        {
            var confirmation = Ui.Text("", 13, Ui.Green);
            confirmation.IsVisible = false;
            var buy = Ui.Button("Añadir a compras");
            buy.Clicked += async (_, _) => await RunAsync(async () =>
            {
                await Api.AgregarCompraAsync(offer);
                confirmation.Text = $"{food.Nombre} añadido a tu lista.";
                confirmation.IsVisible = true;
                buy.Text = "Añadir otro";
            });
            _offers.Add(Ui.Card(Ui.Stack(
                Ui.Heading(offer.NombreNegocio, 17),
                Ui.Text($"Sector {offer.Sector}", 13, Ui.Muted),
                Ui.Text($"Precio: {offer.Precio:0.00}", 18, Ui.Green), buy, confirmation)));
        }
        _detail.IsVisible = true;
        await ((ScrollView)Content!).ScrollToAsync(_detail, ScrollToPosition.Start, true);
    });
}
