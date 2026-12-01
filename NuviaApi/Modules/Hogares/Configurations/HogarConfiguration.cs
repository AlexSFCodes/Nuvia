using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NuviaApi.Modules.Hogares.Models;

namespace NuviaApi.Modules.Hogares.Configurations;

public class HogarConfiguration : IEntityTypeConfiguration<Hogar>
{
    public void Configure(EntityTypeBuilder<Hogar> builder)
    {
        builder.ToTable("Hogares", table =>
        {
            table.HasCheckConstraint("CK_Hogares_Presupuesto", "[Presupuesto] >= 0");
            table.HasCheckConstraint("CK_Hogares_TamanoHogar", "[TamanoHogar] >= 1");
            table.HasCheckConstraint("CK_Hogares_RestriccionesJson", "ISJSON([Restricciones]) = 1");
        });

        builder.HasKey(hogar => hogar.IdUsuario).HasName("PK_Hogares");
        builder.Property(hogar => hogar.IdUsuario).ValueGeneratedNever();
        builder.Property(hogar => hogar.Presupuesto).HasPrecision(18, 2);
        builder.PrimitiveCollection(hogar => hogar.Restricciones)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        builder.HasOne(hogar => hogar.Usuario)
            .WithOne()
            .HasForeignKey<Hogar>(hogar => hogar.IdUsuario)
            .HasConstraintName("FK_Hogares_Usuarios_IdUsuario")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
