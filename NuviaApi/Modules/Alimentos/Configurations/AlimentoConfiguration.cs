using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NuviaApi.Modules.Alimentos.Models;

namespace NuviaApi.Modules.Alimentos.Configurations;

public class AlimentoConfiguration : IEntityTypeConfiguration<Alimento>
{
    public void Configure(EntityTypeBuilder<Alimento> builder)
    {
        builder.ToTable("Alimentos", table =>
            table.HasCheckConstraint("CK_Alimentos_Cantidad", "[Cantidad] > 0"));
        builder.HasKey(alimento => alimento.IdAlimento);
        builder.Property(alimento => alimento.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(alimento => alimento.Categoria).HasMaxLength(80).IsRequired();
        builder.Property(alimento => alimento.UnidadMedida).HasMaxLength(30).IsRequired();
        builder.Property(alimento => alimento.Cantidad).HasPrecision(18, 3);
        builder.HasIndex(alimento => alimento.Nombre);
    }
}
