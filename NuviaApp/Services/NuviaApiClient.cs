using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using NuviaApp.Models;

namespace NuviaApp.Services;

public sealed class ApiException(string message, bool sessionExpired = false) : Exception(message)
{
    public bool SessionExpired { get; } = sessionExpired;
}

public sealed class NuviaApiClient
{
#if ANDROID && DEBUG
    // El emulador Android accede a la API de esta PC mediante 10.0.2.2.
    public const string BaseUrl = "https://10.0.2.2:7118/";
#else
    public const string BaseUrl = "https://localhost:7118/";
#endif
    private readonly HttpClient _http = CrearCliente();

    private static HttpClient CrearCliente()
    {
        var handler = new HttpClientHandler();
#if ANDROID && DEBUG
        // Solo desarrollo: certificado local de ASP.NET, exclusivamente hacia la PC del emulador.
        handler.ServerCertificateCustomValidationCallback = (request, certificate, chain, errors) =>
            errors == System.Net.Security.SslPolicyErrors.None ||
            (request.RequestUri?.Host == "10.0.2.2" && certificate?.Issuer == "CN=localhost");
#endif
        return new HttpClient(handler) { BaseAddress = new Uri(BaseUrl), Timeout = TimeSpan.FromSeconds(20) };
    }
    private string? _accessToken;

    public void CerrarSesion() => _accessToken = null;

    public async Task LoginAsync(string email, string password)
    {
        CerrarSesion();
        var token = await SendAsync<TokenResponse>(HttpMethod.Post, "api/auth/login", new { email, password });
        if (string.IsNullOrWhiteSpace(token.AccessToken))
            throw new ApiException("No se pudo iniciar la sesión. Inténtalo de nuevo.");
        _accessToken = token.AccessToken;
    }

    public async Task RegistrarAsync(string nombreUsuario, string email, string password) =>
        await SendAsync<object>(HttpMethod.Post, "api/auth/register", new { nombreUsuario, email, password });

    public Task<CuentaHogar> ObtenerCuentaAsync() => SendAsync<CuentaHogar>(HttpMethod.Get, "api/cuenta-hogar");
    public Task<CuentaHogar> GuardarHogarAsync(decimal presupuesto, int tamanoHogar, List<string> restricciones) =>
        SendAsync<CuentaHogar>(HttpMethod.Post, "api/cuenta-hogar", new { presupuesto, tamanoHogar, restricciones });
    public Task<List<Alimento>> ObtenerAlimentosAsync(string? nombre) =>
        SendAsync<List<Alimento>>(HttpMethod.Get, "api/alimentos" +
            (string.IsNullOrWhiteSpace(nombre) ? "" : "?nombre=" + Uri.EscapeDataString(nombre.Trim())));
    public Task<Alimento> ObtenerAlimentoAsync(int id) => SendAsync<Alimento>(HttpMethod.Get, $"api/alimentos/{id}");
    public Task<List<Oferta>> ObtenerOfertasAsync(int id) =>
        SendAsync<List<Oferta>>(HttpMethod.Get, $"api/alimentos/{id}/negocios");
    public Task<Compra> AgregarCompraAsync(Oferta oferta) =>
        SendAsync<Compra>(HttpMethod.Post, "api/compras", new { oferta.IdAlimento, oferta.IdUsuario });
    public Task<List<Compra>> ObtenerComprasAsync() => SendAsync<List<Compra>>(HttpMethod.Get, "api/compras");
    public Task<Compra> ActualizarCompradoAsync(int id, bool comprado) =>
        SendAsync<Compra>(HttpMethod.Patch, $"api/compras/{id}/comprado", new { comprado });

    private async Task<T> SendAsync<T>(HttpMethod method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (_accessToken is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        if (body is not null) request.Content = JsonContent.Create(body);
        using var response = await _http.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var expired = response.StatusCode == HttpStatusCode.Unauthorized && _accessToken is not null;
            if (expired) CerrarSesion();
            var message = expired ? "Tu sesión terminó. Inicia sesión otra vez."
                : response.StatusCode == HttpStatusCode.Unauthorized ? (path == "api/auth/login" ? "Correo o contraseña incorrectos." : "Inicia sesión para continuar.")
                : await ErrorMessageAsync(response);
            throw new ApiException(message, expired);
        }
        if (response.Content.Headers.ContentLength == 0 || response.StatusCode == HttpStatusCode.NoContent)
            return default!;
        var content = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(content)) return default!;
        return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions(JsonSerializerDefaults.Web))
            ?? throw new ApiException("La respuesta no pudo leerse. Inténtalo otra vez.");
    }

    private static async Task<string> ErrorMessageAsync(HttpResponseMessage response)
    {
        try
        {
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (json.RootElement.TryGetProperty("mensaje", out var message)) return message.GetString()!;
            if (json.RootElement.TryGetProperty("errors", out var errors))
                return string.Join("\n", errors.EnumerateObject().SelectMany(p => p.Value.EnumerateArray())
                    .Select(v => v.GetString()).Distinct().Take(6));
        }
        catch (JsonException) { }
        return "No se pudo completar la operación. Inténtalo de nuevo.";
    }
}
