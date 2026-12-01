using Microsoft.EntityFrameworkCore;
using NuviaApi.Infrastructure.Persistence;
using NuviaApi.Modules.Alimentos.DTOs;
using NuviaApi.Modules.Alimentos.Models;

namespace NuviaApi.Modules.Alimentos.Services;

public class AlimentoService
{
    private readonly NuviaDbContext _dbContext;

    public AlimentoService(NuviaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<AlimentoDto>> ObtenerCatalogoAsync(
        string? nombre, CancellationToken cancellationToken = default)
    {
        IQueryable<Alimento> alimentos = _dbContext.Alimentos.AsNoTracking();
        var busqueda = nombre?.Trim();
        if (!string.IsNullOrEmpty(busqueda))
        {
            alimentos = alimentos.Where(alimento => alimento.Nombre.Contains(busqueda));
        }

        alimentos = alimentos.OrderBy(alimento => alimento.Nombre)
            .ThenBy(alimento => alimento.IdAlimento);
        if (string.IsNullOrEmpty(busqueda))
        {
            alimentos = alimentos.Take(5);
        }

        return Proyectar(alimentos).ToListAsync(cancellationToken);
    }

    public Task<AlimentoDto?> ObtenerPorIdAsync(int idAlimento, CancellationToken cancellationToken = default)
    {
        return Proyectar(_dbContext.Alimentos.AsNoTracking()
                .Where(alimento => alimento.IdAlimento == idAlimento))
            .SingleOrDefaultAsync(cancellationToken);
    }

    private static IQueryable<AlimentoDto> Proyectar(IQueryable<Alimento> alimentos)
    {
        return alimentos.Select(alimento => new AlimentoDto
        {
            IdAlimento = alimento.IdAlimento,
            Nombre = alimento.Nombre,
            Categoria = alimento.Categoria,
            UnidadMedida = alimento.UnidadMedida,
            Cantidad = alimento.Cantidad
        });
    }
}
