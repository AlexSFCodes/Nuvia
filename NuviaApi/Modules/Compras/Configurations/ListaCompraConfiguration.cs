using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NuviaApi.Modules.Compras.Models;

namespace NuviaApi.Modules.Compras.Configurations;

public class ListaCompraConfiguration : IEntityTypeConfiguration<ListaCompra>
{
    public void Configure(EntityTypeBuilder<ListaCompra> builder)
    {
        builder.ToTable("ListaCompras", table =>
            table.HasCheckConstraint("CK_ListaCompras_Precio", "[Precio] >= 0"));
        builder.HasKey(compra => compra.IdCompras);
        builder.Property(compra => compra.Precio).HasPrecision(18, 2);
        builder.Property(compra => compra.Comprado).HasDefaultValue(false);
        builder.Property(compra => compra.FechaAnadido).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.HasIndex(compra => new { compra.IdUsuarioComprador, compra.FechaAnadido });
        builder.HasOne(compra => compra.UsuarioComprador)
            .WithMany()
            .HasForeignKey(compra => compra.IdUsuarioComprador)
            .HasConstraintName("FK_ListaCompras_Usuarios_IdUsuarioComprador")
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(compra => compra.AlimentoOfrecido)
            .WithMany()
            .HasForeignKey(compra => new { compra.IdAlimento, compra.IdUsuario })
            .HasConstraintName("FK_ListaCompras_AlimentosOfrecidos_IdAlimento_IdUsuario")
            .OnDelete(DeleteBehavior.NoAction);
    }
}
