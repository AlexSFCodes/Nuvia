using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NuviaApi.Infrastructure.Persistence;
using NuviaApi.Modules.Hogares.DTOs;
using NuviaApi.Modules.Hogares.Models;

namespace NuviaApi.Modules.Hogares.Services;

public class HogarService
{
    private readonly NuviaDbContext _dbContext;

    public HogarService(NuviaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CuentaHogarDto?> ObtenerAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var cuenta = await ObtenerCuentaAsync(idUsuario, cancellationToken);
        if (cuenta is null)
        {
            return null;
        }

        var hogar = await _dbContext.Hogares.AsNoTracking()
            .SingleOrDefaultAsync(hogar => hogar.IdUsuario == idUsuario, cancellationToken);
        if (hogar is not null)
        {
            CopiarDatosHogar(cuenta, hogar);
        }

        return cuenta;
    }

    public async Task<(CuentaHogarDto? Cuenta, bool Creado)> GuardarAsync(
        int idUsuario, HogarDto datos, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(datos);

        var cuenta = await ObtenerCuentaAsync(idUsuario, cancellationToken);
        if (cuenta is null)
        {
            return (null, false);
        }

        for (var intento = 0; intento < 2; intento++)
        {
            var hogar = await _dbContext.Hogares
                .SingleOrDefaultAsync(hogar => hogar.IdUsuario == idUsuario, cancellationToken);
            var creado = hogar is null;

            if (hogar is null)
            {
                hogar = new Hogar { IdUsuario = idUsuario };
                _dbContext.Hogares.Add(hogar);
            }

            hogar.Presupuesto = datos.Presupuesto;
            hogar.Restricciones = datos.Restricciones.Select(restriccion => restriccion.Trim()).ToList();
            hogar.TamanoHogar = datos.TamanoHogar;

            if (!creado)
            {
                _dbContext.Entry(hogar).State = EntityState.Modified;
            }

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
                CopiarDatosHogar(cuenta, hogar);
                return (cuenta, creado);
            }
            catch (DbUpdateException exception) when (creado && intento == 0
                && EsErrorSql(exception, "PK_Hogares", 2601, 2627))
            {
                _dbContext.Entry(hogar).State = EntityState.Detached;
            }
            catch (DbUpdateException exception) when (
                EsErrorSql(exception, "FK_Hogares_Usuarios_IdUsuario", 547))
            {
                _dbContext.Entry(hogar).State = EntityState.Detached;
                return (null, false);
            }
        }

        throw new InvalidOperationException("No se pudo guardar el hogar.");
    }

    private Task<CuentaHogarDto?> ObtenerCuentaAsync(int idUsuario, CancellationToken cancellationToken)
    {
        return _dbContext.Usuarios.AsNoTracking()
            .Where(usuario => usuario.IdUsuario == idUsuario)
            .Select(usuario => new CuentaHogarDto
            {
                IdUsuario = usuario.IdUsuario,
                NombreUsuario = usuario.nombreUsuario,
                Email = usuario.email,
                Presupuesto = 0,
                Restricciones = new List<string>(),
                TamanoHogar = 1
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    private static void CopiarDatosHogar(CuentaHogarDto cuenta, Hogar hogar)
    {
        cuenta.Presupuesto = hogar.Presupuesto;
        cuenta.Restricciones = hogar.Restricciones.ToList();
        cuenta.TamanoHogar = hogar.TamanoHogar;
    }

    private static bool EsErrorSql(DbUpdateException exception, string restriccion, params int[] numeros)
    {
        return exception.InnerException is SqlException sqlException
            && numeros.Contains(sqlException.Number)
            && sqlException.Message.Contains(restriccion, StringComparison.Ordinal);
    }
}
