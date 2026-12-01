using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NuviaApi.Infrastructure.Persistence;
using NuviaApi.Modules.Compras.DTOs;
using NuviaApi.Modules.Compras.Models;

namespace NuviaApi.Modules.Compras.Services;

public class CompraService
{
    private readonly NuviaDbContext _dbContext;

    public CompraService(NuviaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<ListaCompraDto>> ObtenerListaAsync(
        int idUsuarioComprador, CancellationToken cancellationToken = default)
    {
        return Proyectar(_dbContext.ListaCompras.AsNoTracking()
                .Where(compra => compra.IdUsuarioComprador == idUsuarioComprador)
                .OrderByDescending(compra => compra.FechaAnadido)
                .ThenByDescending(compra => compra.IdCompras))
            .ToListAsync(cancellationToken);
    }

    public Task<ListaCompraDto?> ObtenerPorIdAsync(
        int idUsuarioComprador, int idCompras, CancellationToken cancellationToken = default)
    {
        return Proyectar(_dbContext.ListaCompras.AsNoTracking()
                .Where(compra => compra.IdUsuarioComprador == idUsuarioComprador
                    && compra.IdCompras == idCompras))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<ListaCompraDto?> AgregarAsync(
        int idUsuarioComprador, AgregarCompraDto datos, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(datos);
        if (!await _dbContext.Usuarios.AnyAsync(
            usuario => usuario.IdUsuario == idUsuarioComprador, cancellationToken))
        {
            return null;
        }

        var oferta = await _dbContext.AlimentosOfrecidos.AsNoTracking()
            .Where(oferta => oferta.IdAlimento == datos.IdAlimento && oferta.IdUsuario == datos.IdUsuario)
            .Select(oferta => new { oferta.Precio })
            .SingleOrDefaultAsync(cancellationToken);
        if (oferta is null)
        {
            return null;
        }

        var compra = new ListaCompra
        {
            IdUsuarioComprador = idUsuarioComprador,
            IdAlimento = datos.IdAlimento,
            IdUsuario = datos.IdUsuario,
            Precio = oferta.Precio,
            Comprado = false,
            FechaAnadido = DateTimeOffset.UtcNow
        };
        _dbContext.ListaCompras.Add(compra);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (EsReferenciaEliminada(exception))
        {
            _dbContext.Entry(compra).State = EntityState.Detached;
            return null;
        }

        return await ObtenerPorIdAsync(idUsuarioComprador, compra.IdCompras, cancellationToken);
    }

    public async Task<ListaCompraDto?> ActualizarCompradoAsync(
        int idUsuarioComprador, int idCompras, bool comprado, CancellationToken cancellationToken = default)
    {
        var filasActualizadas = await _dbContext.ListaCompras
            .Where(compra => compra.IdCompras == idCompras && compra.IdUsuarioComprador == idUsuarioComprador)
            .ExecuteUpdateAsync(actualizacion => actualizacion
                .SetProperty(compra => compra.Comprado, comprado), cancellationToken);

        return filasActualizadas == 0
            ? null
            : await ObtenerPorIdAsync(idUsuarioComprador, idCompras, cancellationToken);
    }

    private static IQueryable<ListaCompraDto> Proyectar(IQueryable<ListaCompra> compras)
    {
        return compras.Select(compra => new ListaCompraDto
        {
            IdCompras = compra.IdCompras,
            IdUsuarioComprador = compra.IdUsuarioComprador,
            IdAlimento = compra.IdAlimento,
            IdUsuario = compra.IdUsuario,
            NombreAlimento = compra.AlimentoOfrecido.Alimento.Nombre,
            Categoria = compra.AlimentoOfrecido.Alimento.Categoria,
            UnidadMedida = compra.AlimentoOfrecido.Alimento.UnidadMedida,
            Cantidad = compra.AlimentoOfrecido.Alimento.Cantidad,
            NombreNegocio = compra.AlimentoOfrecido.Negocio.Usuario.nombreUsuario,
            Sector = compra.AlimentoOfrecido.Negocio.Sector,
            Precio = compra.Precio,
            Comprado = compra.Comprado,
            FechaAnadido = compra.FechaAnadido
        });
    }

    private static bool EsReferenciaEliminada(DbUpdateException exception)
    {
        return exception.InnerException is SqlException { Number: 547 } sqlException
            && (sqlException.Message.Contains("FK_ListaCompras_Usuarios_IdUsuarioComprador", StringComparison.Ordinal)
                || sqlException.Message.Contains("FK_ListaCompras_AlimentosOfrecidos_IdAlimento_IdUsuario", StringComparison.Ordinal));
    }
}
