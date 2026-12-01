using Microsoft.EntityFrameworkCore;
using NuviaApi.Infrastructure.Persistence;
using NuviaApi.Modules.Negocios.DTOs;

namespace NuviaApi.Modules.Negocios.Services;

public class NegocioService
{
    private readonly NuviaDbContext _dbContext;

    public NegocioService(NuviaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<NegocioDto?> ObtenerPorIdAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        return _dbContext.Negocios.AsNoTracking()
            .Where(negocio => negocio.IdUsuario == idUsuario)
            .Select(negocio => new NegocioDto
            {
                IdUsuario = negocio.IdUsuario,
                NombreNegocio = negocio.Usuario.nombreUsuario,
                Sector = negocio.Sector
            })
            .SingleOrDefaultAsync(cancellationToken);
    }
}
