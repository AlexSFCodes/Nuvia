# Nuvia para Windows y Android

App .NET MAUI con cinco vistas: inicio de sesión, registro, cuenta y hogar, catálogo y seguimiento de compras.

Después del login, las pestañas permiten consultar alimentos, actualizar las compras y guardar el presupuesto semanal, las restricciones y el tamaño del hogar. El detalle y las ofertas de cada alimento se muestran dentro del catálogo.

## Ejecutar

Desde la raíz del repositorio, inicia la API:

    dotnet run --project NuviaApi/NuviaApi.csproj --launch-profile https

En otra terminal, inicia la app Windows:

    dotnet build NuviaApp/NuviaApp.csproj -t:Run -f net10.0-windows10.0.19041.0

Requiere los componentes de desarrollo de .NET MAUI para Windows y la base de datos de la API configurada. Usa una cuenta existente o crea una desde Registro.

La dirección del backend local es https://localhost:7118/. Se configura en Services/NuviaApiClient.cs y corresponde al desarrollo en Windows.

## Archivos

- Views: las cinco pantallas en C# y los componentes visuales compartidos.
- Models/ApiModels.cs: los datos JSON que devuelve la API.
- Services/NuviaApiClient.cs: peticiones HTTP, token Bearer y errores.
- AppShell: las tres pestañas de la sesión.
- App: entrada al login y cambio de sesión.

La sesión se conserva en memoria mientras la app está abierta. Al cerrar sesión o caducar el token, se vuelve al login.

Los toggles envían el estado deseado a PATCH /api/compras/{idCompras}/comprado. Si el guardado falla, el toggle vuelve al estado anterior. La API determina el precio y el propietario de cada compra.

La [referencia de endpoints](../NuviaApi/docs/endpoints-catalogo-compras.md) describe los contratos del catálogo y compras. El módulo Hogares de la API contiene los endpoints de cuenta y hogar.
## Android en emulador

Con la API local encendida mediante el perfil https, inicia un emulador Android y ejecuta:

    dotnet build NuviaApp/NuviaApp.csproj -t:Run -f net10.0-android -p:RuntimeIdentifier=android-x64

La compilación Debug de Android usa https://10.0.2.2:7118/ para llegar a la API de esta PC. Acepta el certificado local CN=localhost exclusivamente en esa dirección de desarrollo. Para un teléfono físico o una API publicada, configura la dirección del servidor correspondiente.