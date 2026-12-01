using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NuviaApi.Modules.Negocios.Models;

namespace NuviaApi.Modules.Negocios.Configurations;

public class AlimentoOfrecidoConfiguration : IEntityTypeConfiguration<AlimentoOfrecido>
{
    public void Configure(EntityTypeBuilder<AlimentoOfrecido> builder)
    {
        builder.ToTable("AlimentosOfrecidos", table =>
            table.HasCheckConstraint("CK_AlimentosOfrecidos_Precio", "[Precio] >= 0"));
        builder.HasKey(oferta => new { oferta.IdAlimento, oferta.IdUsuario });
        builder.Property(oferta => oferta.Precio).HasPrecision(18, 2);
        builder.HasOne(oferta => oferta.Alimento)
            .WithMany()
            .HasForeignKey(oferta => oferta.IdAlimento)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(oferta => oferta.Negocio)
            .WithMany()
            .HasForeignKey(oferta => oferta.IdUsuario)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
