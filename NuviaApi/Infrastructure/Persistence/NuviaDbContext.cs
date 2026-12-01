namespace NuviaApi.Infrastructure.Persistence;
using NuviaApi.Modules.Auth.Models;
using NuviaApi.Modules.Hogares.Models;
using Microsoft.EntityFrameworkCore;
public class NuviaDbContext : DbContext
{
    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<Hogar> Hogares { get; set; } = null!;

    public NuviaDbContext(DbContextOptions<NuviaDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NuviaDbContext).Assembly);
    }
}
