using Microsoft.EntityFrameworkCore;
using NuviaApi.Infrastructure.Persistence;
using NuviaApi.Modules.Negocios.DTOs;

namespace NuviaApi.Modules.Negocios.Services;

public class AlimentoOfrecidoService
{
    private readonly NuviaDbContext _dbContext;

    public AlimentoOfrecidoService(NuviaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<AlimentoOfrecidoDto>?> ObtenerPorAlimentoAsync(
        int idAlimento, CancellationToken cancellationToken = default)
    {
        if (!await _dbContext.Alimentos.AnyAsync(
            alimento => alimento.IdAlimento == idAlimento, cancellationToken))
        {
            return null;
        }

        return await _dbContext.AlimentosOfrecidos.AsNoTracking()
            .Where(oferta => oferta.IdAlimento == idAlimento)
            .OrderBy(oferta => oferta.Precio)
            .ThenBy(oferta => oferta.IdUsuario)
            .Select(oferta => new AlimentoOfrecidoDto
            {
                IdAlimento = oferta.IdAlimento,
                IdUsuario = oferta.IdUsuario,
                NombreNegocio = oferta.Negocio.Usuario.nombreUsuario,
                Sector = oferta.Negocio.Sector,
                Precio = oferta.Precio
            })
            .ToListAsync(cancellationToken);
    }
}
