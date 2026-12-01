# Referencia de alimentos negocios y compras

Estos ocho endpoints permiten consultar el catálogo de alimentos, comparar las ofertas de los negocios, guardar una oferta en la lista del usuario autenticado y marcar una compra como comprada o pendiente. La búsqueda por nombre utiliza el mismo endpoint del catálogo con un parámetro opcional.

Los identificadores, nombres y precios de los ejemplos son ficticios. Para ejecutar el flujo completo deben existir alimentos, negocios y ofertas en la base de datos.

## Conexión y autenticación

Con el perfil local `https`, la URL base es:

```text
https://localhost:7118
```

Desde la carpeta `NuviaApi`, puedes iniciar ese perfil con:

```powershell
dotnet run --launch-profile https
```

Obtén un `accessToken` con el endpoint existente `POST /api/auth/login`. En Postman, selecciona **Authorization > Bearer Token** y pega ese valor. Todos los endpoints de esta referencia requieren el encabezado:

```http
Authorization: Bearer TU_ACCESS_TOKEN
```

El POST y el PATCH también requieren un cuerpo JSON y este encabezado:

```http
Content-Type: application/json
```

## Rutas disponibles

| Método | Ruta | Resultado correcto |
| --- | --- | --- |
| GET | `/api/alimentos` | `200`: hasta cinco alimentos, o todas las coincidencias si se envía `nombre` |
| GET | `/api/alimentos/{idAlimento}` | `200`: detalle de un alimento |
| GET | `/api/alimentos/{idAlimento}/negocios` | `200`: negocios que ofrecen ese alimento y sus precios |
| GET | `/api/negocios/{idUsuario}` | `200`: datos públicos de un negocio |
| GET | `/api/compras` | `200`: lista de compras del usuario autenticado |
| GET | `/api/compras/{idCompras}` | `200`: una compra de ese usuario |
| POST | `/api/compras` | `201`: una nueva fila en su lista |
| PATCH | `/api/compras/{idCompras}/comprado` | `200`: compra actualizada con el estado solicitado |

## Identificadores y formatos

`idUsuario` identifica al usuario del **negocio vendedor** en las ofertas, en la ruta del negocio y en el POST de compras. `idUsuarioComprador` identifica al dueño de la lista y se obtiene del token.

La oferta se identifica con la combinación `(idAlimento, idUsuario)`. Ambos registros deben formar una oferta existente; que el alimento y el negocio existan por separado no es suficiente.

Los identificadores son enteros positivos de hasta `2147483647`. Los nombres de los campos JSON usan `camelCase`. Los números decimales se envían como números JSON con punto decimal, por ejemplo `1.75`.

## Consultar el catálogo

```http
GET /api/alimentos
Authorization: Bearer TU_ACCESS_TOKEN
```

Devuelve hasta cinco alimentos ordenados por `nombre` de forma ascendente. Si dos alimentos tienen el mismo nombre, se ordenan por `idAlimento` ascendente. Si no hay alimentos, devuelve `200` con `[]`.

Ejemplo de respuesta `200`:

```json
[
  {
    "idAlimento": 1,
    "nombre": "Arroz",
    "categoria": "Cereales",
    "unidadMedida": "kg",
    "cantidad": 1.25
  },
  {
    "idAlimento": 2,
    "nombre": "Leche",
    "categoria": "Lácteos",
    "unidadMedida": "litro",
    "cantidad": 1
  }
]
```

### Buscar por nombre

```http
GET /api/alimentos?nombre=arroz
Authorization: Bearer TU_ACCESS_TOKEN
```

| Parámetro de consulta | Tipo | Obligatorio | Regla |
| --- | --- | --- | --- |
| `nombre` | Texto | No | Máximo 100 caracteres antes de quitar los espacios exteriores |

La búsqueda devuelve los alimentos cuyo nombre contiene el texto indicado, por ejemplo `Arroz` y `Arroz integral`. Se eliminan los espacios al principio y al final del texto. El orden continúa siendo por nombre y después por identificador.

Con una búsqueda no vacía se devuelven todas las coincidencias, sin el límite de cinco ni paginación. Si `nombre` está vacío o solo contiene espacios, se aplica el catálogo de hasta cinco alimentos. Sin coincidencias, devuelve `200` con `[]`.

Errores específicos: `400` si el parámetro supera los 100 caracteres.

## Consultar un alimento

```http
GET /api/alimentos/1
Authorization: Bearer TU_ACCESS_TOKEN
```

`idAlimento` se envía en la ruta. No requiere cuerpo.

Ejemplo de respuesta `200`:

```json
{
  "idAlimento": 1,
  "nombre": "Arroz",
  "categoria": "Cereales",
  "unidadMedida": "kg",
  "cantidad": 1.25
}
```

Si el alimento no existe, devuelve `404`:

```json
{
  "mensaje": "El alimento no existe."
}
```

## Consultar negocios que ofrecen un alimento

```http
GET /api/alimentos/1/negocios
Authorization: Bearer TU_ACCESS_TOKEN
```

`idAlimento` se envía en la ruta. Devuelve únicamente las ofertas de ese alimento, ordenadas por precio ascendente y después por `idUsuario` ascendente.

Ejemplo de respuesta `200`:

```json
[
  {
    "idAlimento": 1,
    "idUsuario": 2,
    "nombreNegocio": "Mercado Norte",
    "sector": "Norte",
    "precio": 1.75
  },
  {
    "idAlimento": 1,
    "idUsuario": 3,
    "nombreNegocio": "Tienda Sur",
    "sector": "Sur",
    "precio": 2.50
  }
]
```

`nombreNegocio` corresponde a `nombreUsuario` de la cuenta del negocio. Si el alimento existe pero ningún negocio lo ofrece, devuelve `200` con `[]`. Si el alimento no existe, devuelve `404`:

```json
{
  "mensaje": "El alimento no existe."
}
```

Para añadir una de estas ofertas a la lista de compras, utiliza sus valores `idAlimento` e `idUsuario` en el POST.

## Consultar un negocio

```http
GET /api/negocios/2
Authorization: Bearer TU_ACCESS_TOKEN
```

`idUsuario` es el identificador del usuario que tiene el negocio. No requiere cuerpo.

Ejemplo de respuesta `200`:

```json
{
  "idUsuario": 2,
  "nombreNegocio": "Mercado Norte",
  "sector": "Norte"
}
```

Si el usuario no tiene un registro de negocio, o ese usuario no existe, devuelve `404`:

```json
{
  "mensaje": "El negocio no existe."
}
```

## Añadir una oferta a la lista de compras

```http
POST /api/compras
Authorization: Bearer TU_ACCESS_TOKEN
Content-Type: application/json

{
  "idAlimento": 1,
  "idUsuario": 2
}
```

| Campo del cuerpo | Tipo | Obligatorio | Significado |
| --- | --- | --- | --- |
| `idAlimento` | Entero positivo | Sí | Alimento seleccionado |
| `idUsuario` | Entero positivo | Sí | Usuario del negocio que ofrece el alimento |

El servidor obtiene al comprador del token y copia el precio actual de la oferta seleccionada. Asigna `comprado: false` y una fecha UTC al añadir la fila. Los campos adicionales del cuerpo, como `precio`, `idUsuarioComprador`, `comprado` o `fechaAnadido`, se ignoran y no cambian esos valores.

Ejemplo de respuesta `201`, suponiendo que el usuario autenticado tiene el identificador `7`:

```json
{
  "idCompras": 10,
  "idUsuarioComprador": 7,
  "idAlimento": 1,
  "idUsuario": 2,
  "nombreAlimento": "Arroz",
  "categoria": "Cereales",
  "unidadMedida": "kg",
  "cantidad": 1.25,
  "nombreNegocio": "Mercado Norte",
  "sector": "Norte",
  "precio": 1.75,
  "comprado": false,
  "fechaAnadido": "2026-11-30T20:00:00+00:00"
}
```

La respuesta incluye un encabezado `Location` con la URL de `/api/compras/10`, que permite consultar la fila creada.

Cada POST válido crea una nueva fila. Repetir la misma combinación de alimento y negocio añade otra fila a la lista.

Errores específicos:

- `400`: falta un identificador, no es un entero válido o está fuera del intervalo permitido; también se rechazan los cuerpos JSON inválidos.
- `404`: no existe el usuario comprador o no existe la combinación de alimento y negocio seleccionada. También puede ocurrir si una de esas referencias se elimina mientras se procesa la petición.

Respuesta `404`:

```json
{
  "mensaje": "No se encontro el usuario o la oferta seleccionada."
}
```

## Consultar mi lista de compras

```http
GET /api/compras
Authorization: Bearer TU_ACCESS_TOKEN
```

Devuelve únicamente las compras del usuario del token, ordenadas por `fechaAnadido` descendente y después por `idCompras` descendente. No requiere cuerpo ni identificador de comprador.

Ejemplo de respuesta `200`:

```json
[
  {
    "idCompras": 10,
    "idUsuarioComprador": 7,
    "idAlimento": 1,
    "idUsuario": 2,
    "nombreAlimento": "Arroz",
    "categoria": "Cereales",
    "unidadMedida": "kg",
    "cantidad": 1.25,
    "nombreNegocio": "Mercado Norte",
    "sector": "Norte",
    "precio": 1.75,
    "comprado": false,
    "fechaAnadido": "2026-11-30T20:00:00+00:00"
  }
]
```

Si el usuario no tiene compras, devuelve `200` con `[]`. Añadir un parámetro como `?idUsuarioComprador=otroId` no cambia el propietario de la consulta. Se devuelven todas sus filas, sin paginación ni filtro por `comprado`.

## Consultar una compra de mi lista

```http
GET /api/compras/10
Authorization: Bearer TU_ACCESS_TOKEN
```

`idCompras` se envía en la ruta. Devuelve `200` con el mismo objeto JSON mostrado en la respuesta del POST.

Si la compra no existe o pertenece a otro usuario, devuelve `404` con el mismo mensaje en ambos casos:

```json
{
  "mensaje": "La compra no existe en tu lista."
}
```

## Marcar una compra como comprada o pendiente

```http
PATCH /api/compras/10/comprado
Authorization: Bearer TU_ACCESS_TOKEN
Content-Type: application/json

{
  "comprado": true
}
```

`idCompras` identifica la fila de tu lista. El cuerpo requiere el campo booleano `comprado`: envía `true` para marcarla como comprada y `false` para volver a dejarla pendiente.

```json
{
  "comprado": false
}
```

Los valores son booleanos JSON, sin comillas. El campo es obligatorio incluso cuando el valor que envías es `false`.

Devuelve `200` con el objeto completo de la compra y su estado actualizado, para que el frontend pueda actualizar esa fila:

```json
{
  "idCompras": 10,
  "idUsuarioComprador": 7,
  "idAlimento": 1,
  "idUsuario": 2,
  "nombreAlimento": "Arroz",
  "categoria": "Cereales",
  "unidadMedida": "kg",
  "cantidad": 1.25,
  "nombreNegocio": "Mercado Norte",
  "sector": "Norte",
  "precio": 1.75,
  "comprado": true,
  "fechaAnadido": "2026-11-30T20:00:00+00:00"
}
```

La actualización modifica únicamente `comprado`; conserva el precio guardado, la fecha original, la oferta y el propietario. Repetir el mismo valor devuelve `200` y mantiene ese estado. Los campos adicionales del cuerpo se ignoran.

Errores específicos:

- `400`: falta `comprado`, es `null`, es texto como `"true"` o tiene otro tipo incompatible; también si el cuerpo JSON no es válido.
- `404`: la compra no existe o pertenece a otro usuario.

Respuesta `404`:

```json
{
  "mensaje": "La compra no existe en tu lista."
}
```

Para mostrar la lista al cargar la pantalla, utiliza `GET /api/compras`. Cuando cambie el checkbox, envía el estado deseado mediante este PATCH. Tras un `200`, puedes reemplazar la fila con el objeto de la respuesta o volver a consultar el GET. El cambio aparece también en las siguientes consultas de la lista y del detalle.

## Campos de una compra

| Campo | Tipo JSON | Significado |
| --- | --- | --- |
| `idCompras` | Número entero | Identificador de la fila en la lista |
| `idUsuarioComprador` | Número entero | Usuario propietario de la lista |
| `idAlimento` | Número entero | Alimento de la oferta seleccionada |
| `idUsuario` | Número entero | Usuario del negocio vendedor |
| `nombreAlimento` | Texto | Nombre actual del alimento |
| `categoria` | Texto | Categoría actual del alimento |
| `unidadMedida` | Texto | Unidad actual del alimento, por ejemplo `kg` |
| `cantidad` | Número decimal | Cantidad definida en el alimento para esa unidad |
| `nombreNegocio` | Texto | Nombre actual de la cuenta del negocio |
| `sector` | Texto | Sector actual del negocio |
| `precio` | Número decimal | Precio de la oferta guardado al añadir la compra |
| `comprado` | Booleano | Estado guardado de la compra; inicialmente `false` |
| `fechaAnadido` | Texto de fecha ISO 8601 | Momento en que se añadió la compra, en UTC |

El precio de una compra se conserva aunque el negocio cambie su oferta. Los nombres, el sector y las características del alimento se consultan desde sus registros actuales. La cantidad del alimento admite hasta tres decimales y los precios se almacenan con dos decimales.

Las operaciones actuales de compras permiten añadir, listar, consultar filas y cambiar `comprado`. Eliminar una fila requiere un endpoint adicional.

## Errores y encabezados comunes

| Código | Cuándo ocurre |
| --- | --- |
| `400 Bad Request` | Falla la validación de los parámetros de consulta o del cuerpo del POST o PATCH |
| `401 Unauthorized` | Falta un token válido, está caducado o las acciones de compras no pueden obtener un identificador de usuario válido |
| `404 Not Found` | No existe el recurso solicitado; también cuando el identificador de una ruta no es un entero positivo válido |
| `415 Unsupported Media Type` | El POST o PATCH no tiene un tipo de contenido admitido, como cuando se usa `text/plain` o se omite `Content-Type` |

Los errores de validación `400` se generan mediante ASP.NET Core y usan una respuesta de problema con un diccionario `errors`. Su formato difiere de los errores de negocio `404`, que llevan el campo `mensaje` mostrado en los ejemplos. Para `401`, comprueba el estado HTTP sin depender de que exista un cuerpo JSON.

Las respuestas de compras incluyen `Cache-Control` con `no-store`. Las respuestas de estos endpoints muestran los datos públicos del alimento y del negocio, sin contraseñas ni hashes.

## Flujo en Postman

1. Inicia sesión en `/api/auth/login` y copia `accessToken`.
2. Configura **Authorization > Bearer Token** para las peticiones siguientes.
3. Consulta `GET /api/alimentos` o busca con `GET /api/alimentos?nombre=arroz`.
4. Toma un `idAlimento` real y consulta `GET /api/alimentos/{idAlimento}/negocios`.
5. Elige una oferta y envía sus dos identificadores a `POST /api/compras` usando **Body > raw > JSON**.
6. Consulta `GET /api/compras` para ver la fila guardada, o abre la URL devuelta en `Location`.
7. Toma su `idCompras` y envía `PATCH /api/compras/{idCompras}/comprado` con `{"comprado": true}`. Repite con `false` para dejarla pendiente.
