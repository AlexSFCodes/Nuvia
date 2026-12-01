using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NuviaApi.Modules.Negocios.Models;

namespace NuviaApi.Modules.Negocios.Configurations;

public class NegocioConfiguration : IEntityTypeConfiguration<Negocio>
{
    public void Configure(EntityTypeBuilder<Negocio> builder)
    {
        builder.ToTable("Negocios");
        builder.HasKey(negocio => negocio.IdUsuario);
        builder.Property(negocio => negocio.IdUsuario).ValueGeneratedNever();
        builder.Property(negocio => negocio.Sector).HasMaxLength(100).IsRequired();
        builder.HasOne(negocio => negocio.Usuario)
            .WithOne()
            .HasForeignKey<Negocio>(negocio => negocio.IdUsuario)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
