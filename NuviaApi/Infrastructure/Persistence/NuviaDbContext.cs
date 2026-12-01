namespace NuviaApi.Infrastructure.Persistence;
using NuviaApi.Modules.Auth.Models;
using NuviaApi.Modules.Hogares.Models;
using NuviaApi.Modules.Alimentos.Models;
using NuviaApi.Modules.Negocios.Models;
using NuviaApi.Modules.Compras.Models;
using Microsoft.EntityFrameworkCore;
public class NuviaDbContext : DbContext
{
    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<Hogar> Hogares { get; set; } = null!;
    public DbSet<Alimento> Alimentos { get; set; } = null!;
    public DbSet<Negocio> Negocios { get; set; } = null!;
    public DbSet<AlimentoOfrecido> AlimentosOfrecidos { get; set; } = null!;
    public DbSet<ListaCompra> ListaCompras { get; set; } = null!;

    public NuviaDbContext(DbContextOptions<NuviaDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NuviaDbContext).Assembly);
    }
}
